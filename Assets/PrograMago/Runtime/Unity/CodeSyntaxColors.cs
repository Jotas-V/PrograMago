using PrograMago.Application;
using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [RequireComponent(typeof(TMP_InputField))]
    [DisallowMultipleComponent]
    public sealed class CodeSyntaxColors : MonoBehaviour
    {
        private TMP_Text source;
        private string lastText;
        private CodeSyntaxKind[] kinds;

        private void Awake() { source = GetComponent<TMP_InputField>().textComponent; }
        private void OnEnable()
        {
            source.OnPreRenderText += ApplyColors;
            MarkDirty();
        }

        private void ApplyColors(TMP_TextInfo info)
        {
            string text = source.text;
            if (lastText != text)
            {
                lastText = text;
                kinds = CodeSyntaxHighlighter.Classify(text);
            }
            Color32 normal = source.color;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo glyph = info.characterInfo[i];
                if (!glyph.isVisible) continue;
                CodeSyntaxKind kind = glyph.index >= 0 && glyph.index < kinds.Length
                    ? kinds[glyph.index] : CodeSyntaxKind.Plain;
                Color32 color = ColorFor(kind, normal);
                Color32[] colors = info.meshInfo[glyph.materialReferenceIndex].colors32;
                for (int vertex = glyph.vertexIndex; vertex < glyph.vertexIndex + 4; vertex++)
                {
                    color.a = colors[vertex].a;
                    colors[vertex] = color;
                }
            }
        }

        private static Color32 ColorFor(CodeSyntaxKind kind, Color32 normal)
        {
            switch (kind)
            {
                case CodeSyntaxKind.Keyword:
                case CodeSyntaxKind.Annotation: return new Color32(107, 50, 160, 255);
                case CodeSyntaxKind.Type: return new Color32(0, 97, 116, 255);
                case CodeSyntaxKind.String: return new Color32(45, 99, 46, 255);
                case CodeSyntaxKind.Number: return new Color32(138, 67, 13, 255);
                case CodeSyntaxKind.Comment: return new Color32(98, 93, 80, 255);
                default: return normal;
            }
        }

        private void MarkDirty()
        {
            if (source == null) return;
            source.havePropertiesChanged = true;
            source.SetVerticesDirty();
        }

        private void OnDisable()
        {
            if (source != null) source.OnPreRenderText -= ApplyColors;
            MarkDirty();
        }
    }
}
