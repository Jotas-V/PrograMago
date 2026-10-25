using UnityEngine;

namespace PrograMago.UnityIntegration
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ModalEntrance : MonoBehaviour
    {
        [SerializeField] private RectTransform card;
        [SerializeField, Min(.01f)] private float duration = .22f;
        [SerializeField, Range(.9f,1f)] private float initialScale = .94f;
        [SerializeField, Range(1f,1.03f)] private float settleScale = 1.012f;
        private CanvasGroup group;
        private Vector3 restingScale;
        private float elapsed;
        private bool entering;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            if (card != null) restingScale = card.localScale;
        }

        private void OnEnable()
        {
            if (card == null) return;
            transform.SetAsLastSibling();
            elapsed = 0; entering = true;
            group.alpha = 0;
            group.interactable = false;
            // Keep intercepting input over the whole screen even while transparent.
            group.blocksRaycasts = true;
            card.localScale = restingScale * initialScale;
        }

        private void Update()
        {
            if (!entering) return;
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed/duration);
            group.alpha = 1-Mathf.Pow(1-t,3);
            float scale = t < .7f
                ? Mathf.Lerp(initialScale,settleScale,1-Mathf.Pow(1-t/.7f,3))
                : Mathf.Lerp(settleScale,1,Mathf.SmoothStep(0,1,(t-.7f)/.3f));
            card.localScale = restingScale * scale;
            if (t >= 1) {
                entering = false;
                group.alpha = 1; group.interactable = true;
                card.localScale = restingScale;
            }
        }

        private void OnDisable()
        {
            entering = false;
            if (group != null) { group.alpha = 1; group.interactable = true; }
            if (card != null) card.localScale = restingScale;
        }

#if UNITY_EDITOR
        public void Prepare(RectTransform content)
        {
            card = content;
            var authoredGroup = GetComponent<CanvasGroup>();
            authoredGroup.alpha = 1;
            authoredGroup.interactable = authoredGroup.blocksRaycasts = true;
        }
#endif
    }
}
