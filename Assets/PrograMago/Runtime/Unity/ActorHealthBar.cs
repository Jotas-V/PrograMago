using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed class ActorHealthBar : MonoBehaviour
    {
        [SerializeField] private RectTransform fill, trail;
        [SerializeField] private TMP_Text value;
        private float trailFraction, trailDelay, headHeight;
        public GameObject Target { get; private set; }
        public int CurrentLife { get; private set; }
        public int MaximumLife { get; private set; }
        public float FillFraction => MaximumLife > 0 ? (float)CurrentLife / MaximumLife : 0;
        public float TrailFraction => trailFraction;

        public void Bind(GameObject target, int life, int maximum)
        {
            Target = target;
            var sprite = target.GetComponentInChildren<SpriteRenderer>();
            var feet = target.transform.Find("CombatFootAnchor");
            var head = target.transform.Find("CombatHeadAnchor");
            float ground = feet != null ? feet.position.y : sprite.bounds.min.y;
            headHeight = (head != null ? head.position.y : sprite.bounds.max.y) - ground;
            gameObject.SetActive(true);
            SetHealth(life, maximum, false);
        }

        public void Hide()
        {
            Target = null;
            gameObject.SetActive(false);
        }

        public void SetHealth(int life, int maximum, bool animate)
        {
            maximum = Mathf.Max(1, maximum);
            life = Mathf.Clamp(life, 0, maximum);
            if (animate && maximum == MaximumLife && life < CurrentLife) {
                trailFraction = Mathf.Max(trailFraction, FillFraction);
                trailDelay = .12f;
            } else if (!animate || maximum != MaximumLife || life > CurrentLife) {
                trailFraction = (float)life / maximum;
                trailDelay = 0;
            }
            CurrentLife = life; MaximumLife = maximum;
            value.text = $"{life}/{maximum}";
            Render();
        }

        public void Tick(float deltaTime, bool paused)
        {
            if (!paused) {
                if (trailDelay > 0) trailDelay = Mathf.Max(0, trailDelay - deltaTime);
                else trailFraction = Mathf.MoveTowards(trailFraction, FillFraction, deltaTime * 2.5f);
            }
            Render();
        }

        public void Follow(Camera camera, RectTransform arena)
        {
            if (Target == null) return;
            var feet = Target.transform.Find("CombatFootAnchor");
            var sprite = Target.GetComponentInChildren<SpriteRenderer>();
            float ground = feet != null ? feet.position.y : sprite.bounds.min.y;
            Vector3 head = new Vector3(Target.transform.position.x, ground + headHeight, Target.transform.position.z);
            var canvas = arena.GetComponentInParent<Canvas>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(arena, camera.WorldToScreenPoint(head),
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out var position);
            var rect = (RectTransform)transform;
            float margin = rect.rect.width * .5f + 2;
            position.x = Mathf.Clamp(position.x, arena.rect.xMin + margin, arena.rect.xMax - margin);
            rect.anchoredPosition = position + Vector2.up * 7;
        }

        private void Render()
        {
            fill.anchorMax = new Vector2(FillFraction, 1);
            trail.anchorMax = new Vector2(trailFraction, 1);
        }

#if UNITY_EDITOR
        public void Prepare(TMP_FontAsset font, bool wizard)
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.pivot = new Vector2(.5f, 0);
            rect.sizeDelta = new Vector2(66, 25);
            var background = Child("HealthFrame", rect, new Vector2(0, 0), new Vector2(1, .32f));
            var frame = background.GetComponent<UnityEngine.UI.Image>() ?? background.gameObject.AddComponent<UnityEngine.UI.Image>();
            frame.color = new Color32(26, 24, 33, 255); frame.raycastTarget = false;
            var content = Child("HealthContent", background, Vector2.zero, Vector2.one);
            content.offsetMin = new Vector2(2, 2); content.offsetMax = new Vector2(-2, -2);
            var empty = content.GetComponent<UnityEngine.UI.Image>() ?? content.gameObject.AddComponent<UnityEngine.UI.Image>();
            empty.color = new Color32(67, 45, 47, 255); empty.raycastTarget = false;
            trail = Child("HealthDamageTrail", content, Vector2.zero, Vector2.one);
            var trailImage = trail.GetComponent<UnityEngine.UI.Image>() ?? trail.gameObject.AddComponent<UnityEngine.UI.Image>();
            trailImage.color = new Color32(242, 194, 86, 255); trailImage.raycastTarget = false;
            fill = Child("HealthFill", content, Vector2.zero, Vector2.one);
            var fillImage = fill.GetComponent<UnityEngine.UI.Image>() ?? fill.gameObject.AddComponent<UnityEngine.UI.Image>();
            fillImage.color = wizard ? new Color32(89, 200, 111, 255) : new Color32(222, 80, 87, 255);
            fillImage.raycastTarget = false;
            var textRect = Child("HealthValue", rect, new Vector2(-.15f, .36f), new Vector2(1.15f, 1));
            value = textRect.GetComponent<TextMeshProUGUI>() ?? textRect.gameObject.AddComponent<TextMeshProUGUI>();
            value.font = font; value.fontSize = 12; value.enableAutoSizing = false;
            value.alignment = TextAlignmentOptions.Center; value.color = new Color32(255, 245, 214, 255);
            value.raycastTarget = false;
            var shadow = textRect.GetComponent<UnityEngine.UI.Shadow>() ?? textRect.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = new Color32(20, 18, 28, 255); shadow.effectDistance = new Vector2(1, -1);
            SetHealth(wizard ? 10 : 12, wizard ? 10 : 12, false);
        }

        private static RectTransform Child(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var child = parent.Find(name) as RectTransform;
            if (child == null) {
                var item = new GameObject(name, typeof(RectTransform));
                item.transform.SetParent(parent, false); child = (RectTransform)item.transform;
            }
            child.anchorMin = min; child.anchorMax = max;
            child.offsetMin = child.offsetMax = Vector2.zero;
            return child;
        }
#endif
    }
}
