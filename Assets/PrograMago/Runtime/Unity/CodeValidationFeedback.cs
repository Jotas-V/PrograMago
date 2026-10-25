using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed class CodeValidationFeedback : UnityEngine.UI.MaskableGraphic
    {
        private const string Message = "Código validado!";
        [SerializeField] private TMP_Text confirmation;
        [SerializeField, Min(.1f)] private float duration = .8f;
        private Color previousTextColor;
        private float elapsed, strength;
        public bool IsPlaying { get; private set; }

        public void Play()
        {
            Cancel();
            previousTextColor = confirmation.color;
            confirmation.text = Message;
            confirmation.color = color;
            elapsed = 0; strength = 1; IsPlaying = true;
            SetVerticesDirty();
        }

        public void Cancel()
        {
            if (IsPlaying && confirmation != null && confirmation.text == Message) {
                confirmation.text = string.Empty;
                confirmation.color = previousTextColor;
            }
            IsPlaying = false; strength = 0;
            SetVerticesDirty();
        }

        private void Update()
        {
            if (!IsPlaying) return;
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed/duration);
            strength = 1-Mathf.SmoothStep(0,1,t);
            if (t >= 1) Cancel();
            else SetVerticesDirty();
        }

        protected override void OnDisable()
        {
            Cancel();
            base.OnDisable();
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh)
        {
            mesh.Clear();
            if (!IsPlaying) return;
            Rect bounds = rectTransform.rect;
            bounds.xMin += 2; bounds.xMax -= 2; bounds.yMin += 2; bounds.yMax -= 2;
            Frame(mesh,bounds,4,.35f);
            bounds.xMin += 2; bounds.xMax -= 2; bounds.yMin += 2; bounds.yMax -= 2;
            Frame(mesh,bounds,2,1);
        }

        private void Frame(UnityEngine.UI.VertexHelper mesh, Rect r, float width, float opacity)
        {
            var tint = color; tint.a *= strength*opacity;
            Quad(mesh,new Rect(r.xMin,r.yMin,r.width,width),tint);
            Quad(mesh,new Rect(r.xMin,r.yMax-width,r.width,width),tint);
            Quad(mesh,new Rect(r.xMin,r.yMin+width,width,r.height-2*width),tint);
            Quad(mesh,new Rect(r.xMax-width,r.yMin+width,width,r.height-2*width),tint);
        }

        private static void Quad(UnityEngine.UI.VertexHelper mesh, Rect rect, Color tint)
        {
            if (rect.width <= 0 || rect.height <= 0) return;
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector3(rect.xMin,rect.yMin),tint,Vector2.zero);
            mesh.AddVert(new Vector3(rect.xMin,rect.yMax),tint,Vector2.zero);
            mesh.AddVert(new Vector3(rect.xMax,rect.yMax),tint,Vector2.zero);
            mesh.AddVert(new Vector3(rect.xMax,rect.yMin),tint,Vector2.zero);
            mesh.AddTriangle(start,start+1,start+2); mesh.AddTriangle(start,start+2,start+3);
        }

#if UNITY_EDITOR
        public void Prepare(TMP_Text label)
        {
            confirmation = label;
            color = new Color32(42,126,76,255);
            raycastTarget = false;
        }
#endif
    }
}
