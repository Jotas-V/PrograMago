using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [RequireComponent(typeof(TMP_InputField))]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(200)]
    public sealed class CodeTypingPop : MonoBehaviour
    {
        private struct Letter { public int Offset; public float StartedAt; public bool Sparked; }
        private const float Duration = .14f;
        private const int MaximumLetters = 64;
        private readonly List<Letter> letters = new List<Letter>();
        private TMP_InputField input;
        private TMP_Text source;
        private CodeTypingSparks sparks;
        private TMP_MeshInfo[] baseline;
        private string lastText;

        private void Awake()
        {
            input = GetComponent<TMP_InputField>();
            source = input.textComponent;
            lastText = input.text;
            var item = new GameObject("CodeTypingSparks", typeof(RectTransform));
            var rect = item.GetComponent<RectTransform>();
            rect.SetParent(input.textViewport, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            sparks = item.AddComponent<CodeTypingSparks>();
            sparks.Initialize(source);
        }

        private void OnEnable() { source.OnPreRenderText += Rebuilt; }

        internal void Typed(string before, int start, int end)
        {
            if (lastText != before) Clear();
            int inserted = input.text.Length - before.Length + end - start;
            for (int i = letters.Count - 1; i >= 0; i--)
            {
                Letter letter = letters[i];
                if (letter.Offset >= start && letter.Offset < end) letters.RemoveAt(i);
                else if (letter.Offset >= end)
                {
                    letter.Offset += inserted - (end - start);
                    letters[i] = letter;
                }
            }
            lastText = input.text;
            if (inserted == 1 && start < lastText.Length && !char.IsWhiteSpace(lastText[start]))
            {
                if (letters.Count == MaximumLetters) letters.RemoveAt(0);
                letters.Add(new Letter { Offset = start, StartedAt = Time.unscaledTime });
            }
            if (letters.Count > 0) source.havePropertiesChanged = true;
        }

        public void Clear()
        {
            sparks?.Clear();
            if (lastText == input.text) RestoreVertices();
            letters.Clear();
            baseline = null;
            lastText = input.text;
        }

        private void Rebuilt(TMP_TextInfo info)
        {
            if (lastText != input.text) { Clear(); return; }
            // TMP supplies fresh geometry here; never cache the scaled output.
            baseline = letters.Count > 0 ? info.CopyMeshInfoVertexData() : null;
            Apply(info);
        }

        private void LateUpdate()
        {
            if (lastText != input.text) { Clear(); source.havePropertiesChanged = true; return; }
            if (letters.Count == 0 || baseline == null) return;
            RestoreVertices(false);
            letters.RemoveAll(letter => Time.unscaledTime - letter.StartedAt >= Duration);
            Apply(source.textInfo);
            source.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
            if (letters.Count == 0) baseline = null;
        }

        private void RestoreVertices(bool upload = true)
        {
            if (baseline == null || source == null) return;
            TMP_TextInfo info = source.textInfo;
            for (int i = 0; i < info.materialCount && i < baseline.Length; i++)
                Array.Copy(baseline[i].vertices, info.meshInfo[i].vertices,
                    Mathf.Min(baseline[i].vertices.Length, info.meshInfo[i].vertices.Length));
            if (upload) source.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }

        private void Apply(TMP_TextInfo info)
        {
            if (baseline == null) return;
            for (int index = 0; index < letters.Count; index++)
            {
                Letter letter = letters[index];
                float progress = Mathf.Clamp01((Time.unscaledTime - letter.StartedAt) / Duration);
                float scale = progress < .65f
                    ? Mathf.Lerp(.78f, 1.06f, Mathf.SmoothStep(0, 1, progress / .65f))
                    : Mathf.Lerp(1.06f, 1, Mathf.SmoothStep(0, 1, (progress - .65f) / .35f));
                for (int i = 0; i < info.characterCount; i++)
                {
                    TMP_CharacterInfo glyph = info.characterInfo[i];
                    if (glyph.index != letter.Offset || !glyph.isVisible) continue;
                    if (!letter.Sparked)
                    {
                        sparks.Queue(glyph.topRight);
                        letter.Sparked = true;
                        letters[index] = letter;
                    }
                    Vector3[] original = baseline[glyph.materialReferenceIndex].vertices;
                    Vector3[] vertices = info.meshInfo[glyph.materialReferenceIndex].vertices;
                    int vertex = glyph.vertexIndex;
                    Vector3 center = (original[vertex] + original[vertex + 2]) * .5f;
                    for (int corner = vertex; corner < vertex + 4; corner++)
                        vertices[corner] = center + (original[corner] - center) * scale;
                    break;
                }
            }
        }

        private void OnDisable()
        {
            source.OnPreRenderText -= Rebuilt;
            Clear();
        }

        private void OnDestroy() { if (sparks != null) Destroy(sparks.gameObject); }
    }
}
