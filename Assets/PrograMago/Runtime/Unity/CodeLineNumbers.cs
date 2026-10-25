using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [RequireComponent(typeof(TMP_InputField))]
    [DefaultExecutionOrder(100)]
    public sealed class CodeLineNumbers : MonoBehaviour
    {
        public event System.Action<int> ErrorLineChanged;
        private readonly List<TMP_Text> labels = new List<TMP_Text>();
        private readonly List<int> labelNumbers = new List<int>();
        private TMP_InputField input;
        private TMP_Text source;
        private RectTransform gutter;
        private UnityEngine.UI.Image errorBand;
        private int errorOffset = -1;
        private int errorRow = -1;
        private string errorSource;
        private bool revealError;
        private static readonly Color32 NumberColor = new Color32(105, 87, 58, 255);
        private static readonly Color32 ErrorColor = new Color32(156, 39, 49, 255);
        private string lastText;
        private float originalLeft;
        private float gutterWidth;
        private int digits;
        private TMP_FontAsset font;
        private float fontSize;
        private Vector2 viewportSize;

        private void Awake()
        {
            input = GetComponent<TMP_InputField>();
            source = input.textComponent;
            originalLeft = input.textViewport.offsetMin.x;
            var item = new GameObject("CodeLineNumbers", typeof(RectTransform),
                typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.RectMask2D));
            gutter = item.GetComponent<RectTransform>();
            gutter.SetParent(input.textViewport.parent, false);
            gutter.pivot = new Vector2(0, 1);
            var background = item.GetComponent<UnityEngine.UI.Image>();
            background.color = new Color32(105, 87, 58, 16);
            background.raycastTarget = false;
            var band = new GameObject("CodeErrorLine", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            errorBand = band.GetComponent<UnityEngine.UI.Image>();
            errorBand.rectTransform.SetParent(input.textViewport, false);
            errorBand.rectTransform.SetAsFirstSibling();
            errorBand.rectTransform.anchorMin = new Vector2(0, 1);
            errorBand.rectTransform.anchorMax = Vector2.one;
            errorBand.rectTransform.pivot = new Vector2(0, 1);
            errorBand.color = new Color32(196, 39, 49, 44);
            errorBand.raycastTarget = false;
            band.SetActive(false);
            UpdateLayout(1);
        }

        public void ShowError(int line, int column)
        {
            string text = input.text;
            int offset = 0;
            for (int current = 1; current < line && offset < text.Length;)
            {
                char character = text[offset++];
                if (character == '\r')
                {
                    if (offset < text.Length && text[offset] == '\n') offset++;
                    current++;
                }
                else if (character == '\n') current++;
            }
            for (int current = 1; current < column && offset < text.Length &&
                text[offset] != '\r' && text[offset] != '\n'; current++) offset++;
            errorOffset = offset;
            errorSource = text;
            revealError = true;
        }

        public void ClearError()
        {
            errorOffset = errorRow = -1;
            errorSource = null;
            revealError = false;
            if (errorBand != null) errorBand.gameObject.SetActive(false);
            foreach (TMP_Text label in labels) label.color = NumberColor;
        }

        private void OnEnable()
        {
            gutter.gameObject.SetActive(true);
        }

        private bool UpdateLayout(int lineCount)
        {
            string text = input.text;
            bool changed = lastText != text;
            lastText = text;

            int requiredDigits = Mathf.Max(1, lineCount).ToString().Length;
            if (digits != requiredDigits || font != source.font || fontSize != source.fontSize)
            {
                digits = requiredDigits;
                font = source.font;
                fontSize = source.fontSize;
                gutterWidth = Mathf.Max(40, source.GetPreferredValues(new string('8', digits)).x + 16);
                changed = true;
            }
            var viewport = input.textViewport;
            var min = viewport.offsetMin;
            min.x = originalLeft + gutterWidth + 10;
            viewport.offsetMin = min;
            gutter.anchorMin = viewport.anchorMin;
            gutter.anchorMax = new Vector2(viewport.anchorMin.x, viewport.anchorMax.y);
            float gutterLeft = Mathf.Max(0, originalLeft - 8);
            gutter.offsetMin = new Vector2(gutterLeft, viewport.offsetMin.y);
            gutter.offsetMax = new Vector2(gutterLeft + gutterWidth, viewport.offsetMax.y);
            if (viewportSize != viewport.rect.size)
            {
                viewportSize = viewport.rect.size;
                changed = true;
            }
            return changed;
        }

        private void LateUpdate()
        {
            if (errorOffset >= 0 && errorSource != input.text) ClearError();
            // Create and activate labels before Canvas rebuilds its graphic/material lists.
            if (UpdateLayout(source.textInfo.lineCount) || source.havePropertiesChanged) source.ForceMeshUpdate();
            // A wider number column can wrap the code again at a digit boundary.
            // Settle its width using the rendered rows before placing the labels.
            while (digits != Mathf.Max(1, source.textInfo.lineCount).ToString().Length)
            {
                UpdateLayout(source.textInfo.lineCount);
                source.ForceMeshUpdate();
            }
            RenderError(source.textInfo);
            RenderNumbers(source.textInfo);
        }

        private void RenderError(TMP_TextInfo info)
        {
            if (errorOffset < 0) return;
            int previousRow = errorRow;
            errorRow = 0;
            for (int i = 0; i < info.characterCount && info.characterInfo[i].index <= errorOffset; i++)
                errorRow = info.characterInfo[i].lineNumber;
            TMP_LineInfo line = info.lineInfo[errorRow];
            float scale = source.fontSize / source.font.faceInfo.pointSize * source.font.faceInfo.scale;
            float top = info.characterCount > 0 ? line.ascender : source.rectTransform.rect.yMax;
            float height = info.characterCount > 0 ? Mathf.Max(line.lineHeight, line.ascender - line.descender)
                : source.font.faceInfo.lineHeight * scale;
            var viewport = input.textViewport;
            float viewportTop = viewport.InverseTransformPoint(source.transform.TransformPoint(new Vector3(0, top, 0))).y;
            if (revealError)
            {
                revealError = false;
                float delta = viewportTop > viewport.rect.yMax ? viewport.rect.yMax - viewportTop
                    : viewportTop - height < viewport.rect.yMin ? viewport.rect.yMin - (viewportTop - height) : 0;
                float overflow = source.preferredHeight - viewport.rect.height;
                if (delta != 0 && overflow > 0 && input.verticalScrollbar != null)
                {
                    input.verticalScrollbar.value = Mathf.Clamp01(
                        (source.rectTransform.anchoredPosition.y + delta) / overflow);
                    viewportTop = viewport.InverseTransformPoint(source.transform.TransformPoint(new Vector3(0, top, 0))).y;
                }
            }
            errorBand.rectTransform.anchoredPosition = new Vector2(0, viewportTop - viewport.rect.yMax);
            errorBand.rectTransform.sizeDelta = new Vector2(0, height);
            errorBand.gameObject.SetActive(true);
            if (errorRow != previousRow) ErrorLineChanged?.Invoke(errorRow + 1);
        }

        private void RenderNumbers(TMP_TextInfo info)
        {
            int used = 0;
            for (int i = 0; i < info.lineCount; i++)
            {
                TMP_LineInfo line = info.lineInfo[i];
                if (line.firstCharacterIndex >= info.characterCount) continue;
                float top = GutterY(line.ascender);
                float bottom = GutterY(line.descender);
                if (top < gutter.rect.yMin || bottom > gutter.rect.yMax) continue;
                RenderNumber(used++, i + 1, GutterY(line.baseline));
            }
            if (info.characterCount == 0 && input.text.Length == 0)
            {
                float scale = source.fontSize / source.font.faceInfo.pointSize * source.font.faceInfo.scale;
                float baseline = source.rectTransform.rect.yMax - source.font.faceInfo.ascentLine * scale;
                RenderNumber(used++, 1, GutterY(baseline));
            }
            for (int i = used; i < labels.Count; i++) labels[i].gameObject.SetActive(false);
        }

        private float GutterY(float sourceY)
        {
            return gutter.InverseTransformPoint(source.transform.TransformPoint(new Vector3(0, sourceY, 0))).y;
        }

        private void RenderNumber(int index, int number, float baseline)
        {
            if (index == labels.Count)
            {
                var item = new GameObject("LineNumber", typeof(RectTransform), typeof(TextMeshProUGUI));
                var text = item.GetComponent<TextMeshProUGUI>();
                text.rectTransform.SetParent(gutter, false);
                text.rectTransform.anchorMin = text.rectTransform.anchorMax = Vector2.one;
                text.rectTransform.pivot = new Vector2(1, .5f);
                text.alignment = TextAlignmentOptions.BaselineRight;
                text.margin = Vector4.zero;
                text.enableAutoSizing = false;
                text.textWrappingMode = TextWrappingModes.NoWrap;
                text.overflowMode = TextOverflowModes.Overflow;
                text.richText = false;
                text.raycastTarget = false;
                labels.Add(text);
                labelNumbers.Add(0);
            }
            TMP_Text label = labels[index];
            label.gameObject.SetActive(true);
            label.color = number == errorRow + 1 ? ErrorColor : NumberColor;
            label.font = source.font;
            label.fontSize = source.fontSize;
            label.rectTransform.sizeDelta = new Vector2(gutterWidth - 16, source.fontSize * 1.5f);
            label.rectTransform.anchoredPosition = new Vector2(-8, baseline);
            if (labelNumbers[index] != number)
            {
                labelNumbers[index] = number;
                label.SetText(number.ToString());
            }
        }

        private void OnDisable()
        {
            ClearError();
            if (gutter != null) gutter.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (input != null && input.textViewport != null)
            {
                var min = input.textViewport.offsetMin;
                min.x = originalLeft;
                input.textViewport.offsetMin = min;
            }
            if (gutter != null) Destroy(gutter.gameObject);
            if (errorBand != null) Destroy(errorBand.gameObject);
        }
    }
}
