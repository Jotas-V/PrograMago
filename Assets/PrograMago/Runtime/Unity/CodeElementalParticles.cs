using PrograMago.Application;
using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [DefaultExecutionOrder(300)]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CodeElementalParticles : UnityEngine.UI.MaskableGraphic
    {
        private struct Particle
        {
            public CodeNameElement Element;
            public Vector2 Position;
            public float Size;
            public Color32 Color;
        }

        private readonly Particle[] particles = new Particle[64];
        private TMP_InputField input;
        private TMP_Text source;
        private string lastText;
        private CodeNameElement[] elements;
        private bool hasNames;

        public int ActiveParticleCount { get; private set; }
        internal bool HasNames { get { RefreshNames(); return hasNames && isActiveAndEnabled; } }

        internal void Initialize(TMP_InputField editor)
        {
            input = editor;
            source = editor.textComponent;
            raycastTarget = false;
            maskable = true;
            RefreshNames();
        }

        public static Color32 ColorFor(CodeNameElement element)
        {
            switch (element)
            {
                case CodeNameElement.Fire: return new Color32(186, 39, 25, 255);
                case CodeNameElement.Lightning: return new Color32(147, 103, 0, 255);
                case CodeNameElement.Water: return new Color32(0, 105, 184, 255);
                default: return Color.white;
            }
        }

        private void RefreshNames()
        {
            if (source == null || lastText == source.text) return;
            lastText = source.text;
            elements = ElementalCodeNames.Classify(lastText);
            hasNames = false;
            foreach (CodeNameElement element in elements)
                if (element != CodeNameElement.None) { hasNames = true; break; }
        }

        private CodeNameElement ElementAt(TMP_CharacterInfo glyph) =>
            glyph.index >= 0 && glyph.index < elements.Length ? elements[glyph.index] : CodeNameElement.None;

        private bool InViewport(TMP_CharacterInfo glyph)
        {
            Vector2 min = input.textViewport.InverseTransformPoint(source.transform.TransformPoint(glyph.bottomLeft));
            Vector2 max = input.textViewport.InverseTransformPoint(source.transform.TransformPoint(glyph.topRight));
            return input.textViewport.rect.Overlaps(Rect.MinMaxRect(min.x, min.y, max.x, max.y));
        }

        // Called after the typing pop, on freshly restored reference vertices.
        internal void AnimateLetters(TMP_TextInfo info)
        {
            if (!HasNames) return;
            float time = Time.unscaledTime;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo glyph = info.characterInfo[i];
                CodeNameElement element = ElementAt(glyph);
                if (!glyph.isVisible || element == CodeNameElement.None || !InViewport(glyph)) continue;
                float phase = glyph.index * .7f;
                Vector3 movement;
                float scale = 1;
                if (element == CodeNameElement.Fire)
                {
                    movement = new Vector3(Mathf.Sin(time * 9 + phase) * .009f,
                        Mathf.Sin(time * 7 + phase) * .035f) * source.fontSize;
                    scale += Mathf.Sin(time * 6 + phase) * .012f;
                }
                else if (element == CodeNameElement.Lightning)
                {
                    movement = new Vector3(Mathf.Sin(time * 24 + phase) * .009f,
                        Mathf.Sin(time * 20 + phase) * .01f) * source.fontSize;
                    scale += Mathf.Pow(Mathf.Max(0, Mathf.Sin(time * 6)), 8) * .035f;
                }
                else movement = new Vector3(0, Mathf.Sin(time * 2.6f + phase) * source.fontSize * .045f);
                Vector3[] vertices = info.meshInfo[glyph.materialReferenceIndex].vertices;
                int vertex = glyph.vertexIndex;
                Vector3 center = (vertices[vertex] + vertices[vertex + 2]) * .5f;
                Color32 color = ColorFor(element);
                float brightness = 1 + Mathf.Sin(time * (element == CodeNameElement.Lightning ? 9 : 3) + phase) * .035f;
                color.r = (byte)Mathf.Clamp(color.r * brightness, 0, 255);
                color.g = (byte)Mathf.Clamp(color.g * brightness, 0, 255);
                color.b = (byte)Mathf.Clamp(color.b * brightness, 0, 255);
                Color32[] colors = info.meshInfo[glyph.materialReferenceIndex].colors32;
                for (int corner = vertex; corner < vertex + 4; corner++)
                {
                    vertices[corner] = center + (vertices[corner] - center) * scale + movement;
                    color.a = colors[corner].a;
                    colors[corner] = color;
                }
            }
        }

        private void LateUpdate()
        {
            int previous = ActiveParticleCount;
            ActiveParticleCount = 0;
            if (HasNames && source.canvas != null && source.canvas.isActiveAndEnabled)
            {
                TMP_TextInfo info = source.textInfo;
                for (int i = 0; i < info.characterCount && ActiveParticleCount < particles.Length; i++)
                {
                    TMP_CharacterInfo glyph = info.characterInfo[i];
                    CodeNameElement element = ElementAt(glyph);
                    if (element == CodeNameElement.None || !glyph.isVisible || !InViewport(glyph)) continue;
                    float left = glyph.bottomLeft.x, right = glyph.topRight.x, top = glyph.ascender;
                    int end = i;
                    while (end + 1 < info.characterCount && info.characterInfo[end + 1].lineNumber == glyph.lineNumber &&
                        ElementAt(info.characterInfo[end + 1]) == element && info.characterInfo[end + 1].isVisible)
                    {
                        end++;
                        right = info.characterInfo[end].topRight.x;
                    }
                    Emit(element, left, right, top, glyph.descender, glyph.index);
                    i = end;
                }
            }
            if (previous != 0 || ActiveParticleCount != 0) SetVerticesDirty();
        }

        private void Emit(CodeNameElement element, float left, float right, float top, float bottom, int seed)
        {
            float size = Mathf.Max(1.8f, source.fontSize * .07f);
            for (int i = 0; i < 4 && ActiveParticleCount < particles.Length; i++)
            {
                float phase = Mathf.Repeat(Time.unscaledTime * (element == CodeNameElement.Water ? .8f : 1.25f) + seed * .137f + i * .23f, 1);
                float horizontal = Mathf.Repeat(seed * .173f + i * .271f, 1);
                Color32 color = element == CodeNameElement.Fire ? new Color32(240, 83, 13, 255)
                    : element == CodeNameElement.Water ? new Color32(0, 139, 214, 255) : new Color32(222, 158, 0, 255);
                color.a = (byte)(element == CodeNameElement.Lightning
                    ? Mathf.Lerp(45, 230, Mathf.Pow(Mathf.Max(0, Mathf.Sin(phase * Mathf.PI * 4)), 2))
                    : Mathf.Lerp(220, 20, phase));
                float rise = element == CodeNameElement.Water ? 1 - phase : phase;
                float drift = Mathf.Sin(phase * 5 + seed) * size * .3f;
                Vector2 position;
                switch (i)
                {
                    case 0:
                        position = new Vector2(Mathf.Lerp(left, right, horizontal) + drift,
                            top + size * (.25f + rise * 1.5f));
                        break;
                    case 1:
                        position = new Vector2(right + size * 1.8f + drift,
                            Mathf.Lerp(bottom, top, horizontal));
                        break;
                    case 2:
                        // Leave room for the entire flame/bolt/drop below the word.
                        position = new Vector2(Mathf.Lerp(left, right, horizontal) + drift,
                            bottom - size * 4.3f + size * rise * .4f);
                        break;
                    default:
                        position = new Vector2(left - size * 1.8f + drift,
                            Mathf.Lerp(bottom, top, horizontal));
                        break;
                }
                particles[ActiveParticleCount++] = new Particle {
                    Element = element, Size = size * Mathf.Lerp(1.1f, .55f, phase), Color = color,
                    Position = position
                };
            }
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh)
        {
            mesh.Clear();
            for (int i = 0; i < ActiveParticleCount; i++)
            {
                Particle p = particles[i];
                Vector2 at = p.Position;
                float size = p.Size;
                if (p.Element == CodeNameElement.Fire)
                {
                    Quad(mesh, at + new Vector2(-size, 0), at + new Vector2(size, size * 2), p.Color);
                    Quad(mesh, at + new Vector2(0, size), at + new Vector2(size, size * 3.5f), p.Color);
                    Color32 core = new Color32(255, 178, 28, p.Color.a);
                    Quad(mesh, at + new Vector2(-size * .4f, 0), at + new Vector2(size * .6f, size * 1.6f), core);
                }
                else if (p.Element == CodeNameElement.Lightning)
                {
                    Vector2 a = at + new Vector2(size, size * 3), b = at + new Vector2(-size, size);
                    Vector2 c = at + new Vector2(size, size), d = at + new Vector2(-size, -size);
                    Stroke(mesh, a, b, size * .8f, p.Color);
                    Stroke(mesh, b, c, size * .8f, p.Color);
                    Stroke(mesh, c, d, size * .8f, p.Color);
                }
                else
                {
                    Polygon(mesh, at + Vector2.down * size, at + Vector2.left * size,
                        at + Vector2.up * size * 2, at + Vector2.right * size, p.Color);
                    Quad(mesh, at + new Vector2(-size * .35f, 0), at + new Vector2(size * .1f, size * .7f),
                        new Color32(100, 222, 245, p.Color.a));
                }
            }
        }

        private static void Quad(UnityEngine.UI.VertexHelper mesh, Vector2 min, Vector2 max, Color32 color) =>
            Polygon(mesh, min, new Vector2(min.x, max.y), max, new Vector2(max.x, min.y), color);

        private static void Stroke(UnityEngine.UI.VertexHelper mesh, Vector2 start, Vector2 end, float width, Color32 color)
        {
            Vector2 normal = new Vector2(-(end - start).y, (end - start).x).normalized * width * .5f;
            Polygon(mesh, start - normal, start + normal, end + normal, end - normal, color);
        }

        private static void Polygon(UnityEngine.UI.VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 color)
        {
            int vertex = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero); mesh.AddVert(b, color, Vector2.zero);
            mesh.AddVert(c, color, Vector2.zero); mesh.AddVert(d, color, Vector2.zero);
            mesh.AddTriangle(vertex, vertex + 1, vertex + 2); mesh.AddTriangle(vertex + 2, vertex + 3, vertex);
        }
    }
}
