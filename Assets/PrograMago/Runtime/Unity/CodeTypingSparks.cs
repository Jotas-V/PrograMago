using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [DefaultExecutionOrder(300)]
    [RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
    public sealed class CodeTypingSparks : UnityEngine.UI.MaskableGraphic
    {
        private struct Spark { public Vector2 Origin, Velocity; public float StartedAt; public Color32 Color; }
        private const int MaximumSparks = 48;
        private const float Lifetime = .18f;
        private readonly Spark[] sparks = new Spark[MaximumSparks];
        private TMP_Text source;
        private int count;
        private bool queued, dirty;
        private Vector2 queuedOrigin;
        private float queuedAt;
        private float lastEmission = float.NegativeInfinity;

        internal void Initialize(TMP_Text text)
        {
            source = text;
            raycastTarget = false;
            maskable = true;
        }

        // Called during TMP's mesh generation: only queue data here, never rebuild UI.
        internal void Queue(Vector2 sourceOrigin)
        {
            queuedOrigin = sourceOrigin;
            queuedAt = Time.unscaledTime;
            queued = true;
        }

        internal void Clear()
        {
            count = 0;
            queued = false;
            dirty = true;
            lastEmission = float.NegativeInfinity;
        }

        private void LateUpdate()
        {
            float now = Time.unscaledTime;
            dirty |= count > 0;
            for (int i = count - 1; i >= 0; i--)
                if (now - sparks[i].StartedAt >= Lifetime) sparks[i] = sparks[--count];
            if (queued)
            {
                queued = false;
                Vector2 local = rectTransform.InverseTransformPoint(source.transform.TransformPoint(queuedOrigin));
                if (now - queuedAt < Lifetime && now - lastEmission >= .035f &&
                    rectTransform.rect.Contains(local) && count <= MaximumSparks - 3)
                {
                    lastEmission = now;
                    for (int i = 0; i < 3; i++)
                        sparks[count++] = new Spark {
                            Origin = queuedOrigin,
                            Velocity = i == 0 ? new Vector2(-26, 30) : i == 1 ? new Vector2(8, 42) : new Vector2(30, 20),
                            StartedAt = now,
                            Color = i == 1 ? new Color32(143, 65, 187, 255) : new Color32(181, 104, 25, 255)
                        };
                    dirty = true;
                }
            }
            if (dirty) { dirty = false; SetVerticesDirty(); }
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vertices)
        {
            vertices.Clear();
            if (source == null) return;
            for (int i = 0; i < count; i++)
            {
                Spark spark = sparks[i];
                float age = Mathf.Max(0, Time.unscaledTime - spark.StartedAt);
                float progress = Mathf.Clamp01(age / Lifetime);
                Vector2 origin = rectTransform.InverseTransformPoint(source.transform.TransformPoint(spark.Origin));
                Vector2 point = origin + spark.Velocity * age + Vector2.down * (120 * age * age);
                point = new Vector2(Mathf.Round(point.x), Mathf.Round(point.y));
                float radius = Mathf.Max(1, Mathf.Round(2 * (1 - .5f * progress)));
                Color32 color = spark.Color;
                color.a = (byte)(255 * (1 - progress));
                int start = vertices.currentVertCount;
                vertices.AddVert(point + new Vector2(-radius, -radius), color, Vector2.zero);
                vertices.AddVert(point + new Vector2(-radius, radius), color, Vector2.zero);
                vertices.AddVert(point + new Vector2(radius, radius), color, Vector2.zero);
                vertices.AddVert(point + new Vector2(radius, -radius), color, Vector2.zero);
                vertices.AddTriangle(start, start + 1, start + 2);
                vertices.AddTriangle(start, start + 2, start + 3);
            }
        }

        protected override void OnDisable() { Clear(); base.OnDisable(); }
    }
}
