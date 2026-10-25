using System.Collections;
using PrograMago.Application;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PrograMago.UnityIntegration
{
    public sealed class GameIntroduction : MonoBehaviour
    {
        private GameplayBootstrapper owner;
        private IntroductionDialogue dialogue;
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform screen, panel, portrait;
        [SerializeField] private TMP_Text title, body, prompt;
        [SerializeField] private UnityEngine.UI.Button previous, next, skip, surface;
        [SerializeField] private RectTransform[] shades = new RectTransform[4], borders = new RectTransform[4];
        private bool ending;
        public bool IsActive { get; private set; }
        public bool IsTransitioning { get; private set; }
        public int StepIndex => dialogue == null ? 0 : dialogue.StepIndex;
        public RectTransform FocusTarget { get; private set; }

        public void Initialize(GameplayBootstrapper game)
        {
            owner = game;
            surface.onClick.AddListener(Advance);
            previous.onClick.AddListener(Previous); next.onClick.AddListener(Advance); skip.onClick.AddListener(Skip);
        }

#if UNITY_EDITOR
        public void PreparePresentation(TMP_FontAsset font, Sprite mage)
        {
            canvas = GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            if (screen != null) { PrepareClickSurface(); return; }
            screen = GetComponent<RectTransform>();
            var scaler = GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            group = GetComponent<CanvasGroup>();
            surface = Button("IntroductionClickSurface", screen, "", font, Vector2.zero, Vector2.one);
            surface.GetComponent<UnityEngine.UI.Image>().color = Color.clear;
            for(int i=0;i<4;i++) {
                shades[i] = Image("IntroductionShade"+i, screen, new Color32(8, 13, 24, 190)).rectTransform;
                borders[i] = Image("IntroductionFocus"+i, screen, new Color32(237, 190, 91, 255)).rectTransform;
            }
            var mageImage = Image("IntroductionMage", screen, Color.white);
            mageImage.sprite = mage; mageImage.preserveAspect = true;
            portrait = mageImage.rectTransform;
            panel = Image("IntroductionDialoguePanel", screen, new Color32(231, 216, 176, 255)).rectTransform;
            var trim = CreateRect("IntroductionPanelTrim", panel);
            trim.gameObject.AddComponent<CanvasRenderer>(); trim.gameObject.AddComponent<PaperPanelBorder>();
            Anchors(trim, Vector2.zero, Vector2.one);
            title = Label("IntroductionTitle", panel, font, 27, new Vector2(.025f,.75f), new Vector2(.975f,.96f));
            title.fontStyle = FontStyles.Bold;
            body = Label("IntroductionDialogueText", panel, font, 28, new Vector2(.025f,.25f), new Vector2(.975f,.74f));
            prompt = Label("IntroductionPrompt", panel, font, 19, new Vector2(.025f,.035f), new Vector2(.53f,.20f));
            previous = Button("IntroductionPrevious", panel, "Anterior", font, new Vector2(.55f,.04f), new Vector2(.69f,.21f));
            next = Button("IntroductionNext", panel, "Próximo", font, new Vector2(.70f,.04f), new Vector2(.84f,.21f));
            skip = Button("IntroductionSkip", panel, "Pular", font, new Vector2(.85f,.04f), new Vector2(.975f,.21f));
            Anchors(panel, new Vector2(.18f,.025f), new Vector2(.97f,.30f));
            Anchors(portrait, new Vector2(.02f,.025f), new Vector2(.18f,.33f));
            var preview = new IntroductionDialogue();
            title.text = "MAGO GUIA · 1/7 — " + preview.Title;
            body.text = preview.Text;
            prompt.text = "Clique para continuar";
            canvas.enabled = false; group.blocksRaycasts = false;
            PrepareClickSurface();
        }

        private void PrepareClickSurface()
        {
            var image = surface.GetComponent<UnityEngine.UI.Image>();
            image.sprite = null; image.type = UnityEngine.UI.Image.Type.Simple;
            image.color = Color.clear; image.raycastTarget = true;
            surface.targetGraphic = image;
            surface.transition = UnityEngine.UI.Selectable.Transition.None;
            surface.transform.localScale = Vector3.one;
            foreach (var border in surface.GetComponentsInChildren<PaperPanelBorder>(true)) border.enabled = false;
            var juice = surface.GetComponent<ButtonJuice>();
            if (juice != null) UnityEngine.Object.DestroyImmediate(juice);
        }
#endif

        public void Begin()
        {
            if (IsActive || !owner.BeginIntroduction()) return;
            dialogue = new IntroductionDialogue(); ending = false; IsActive = true;
            canvas.enabled = true; group.alpha = 1; group.blocksRaycasts = true;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            RenderStep();
        }

        public void Advance()
        {
            if (!IsActive || IsTransitioning || ending) return;
            int old = StepIndex; dialogue.Click();
            if (dialogue.IsFinished) { Skip(); return; }
            if (old != StepIndex) StartCoroutine(ChangeStep());
            else body.maxVisibleCharacters = dialogue.VisibleCharacters;
        }

        public void Previous()
        {
            if (!IsActive || IsTransitioning || ending || StepIndex == 0) return;
            dialogue.Previous(); StartCoroutine(ChangeStep());
        }

        public void Skip()
        {
            if (!IsActive || ending) return;
            ending = true; dialogue.Skip();
            StartCoroutine(Finish());
        }

        private IEnumerator ChangeStep()
        {
            IsTransitioning = true;
            bool book = StepIndex == 3 || StepIndex == 4;
            if (book && !owner.IsGrimoireActive) owner.OpenGrimoire();
            while (book && owner.IsGrimoireActive && !owner.IntroductionBookReady) yield return null;
            if (owner.IntroductionBookReady) owner.Grimoire.IsIntroductionView = true;
            if (!book && owner.IsGrimoireActive) {
                owner.CloseIntroductionBook();
                while(owner.IsGrimoireActive) yield return null;
            }
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            IsTransitioning = false;
            if (!ending) RenderStep();
        }

        private IEnumerator Finish()
        {
            while(IsTransitioning) yield return null;
            IsTransitioning = true;
            if(owner.IsGrimoireActive) {
                owner.CloseIntroductionBook();
                while(owner.IsGrimoireActive) yield return null;
            }
            for(float elapsed=0; elapsed<.2f; elapsed+=Time.unscaledDeltaTime) {
                group.alpha = 1-elapsed/.2f; yield return null;
            }
            IsActive = false; IsTransitioning = false;
            FocusTarget = null; group.blocksRaycasts = false; canvas.enabled = false;
            owner.EndIntroduction();
        }

        private void RenderStep()
        {
            FocusTarget = owner.IntroductionTarget(StepIndex);
            title.text = $"MAGO GUIA · {StepIndex+1}/7 — {dialogue.Title}";
            body.text = dialogue.Text; body.maxVisibleCharacters = dialogue.VisibleCharacters;
            next.GetComponentInChildren<TMP_Text>().text = StepIndex == 6 ? "Começar" : "Próximo";
            previous.interactable = StepIndex > 0;
            bool top = StepIndex == 1 || StepIndex == 4;
            Anchors(panel, new Vector2(.18f, top ? .71f : .025f), new Vector2(.97f, top ? .985f : .30f));
            Anchors(portrait, new Vector2(.02f, top ? .69f : .025f), new Vector2(.18f, top ? .985f : .33f));
        }

        private void Update()
        {
            if (!IsActive) return;
            if (!IsTransitioning && !ending) {
                dialogue.Tick(Time.unscaledDeltaTime);
                body.maxVisibleCharacters = dialogue.VisibleCharacters;
                prompt.text = dialogue.IsTyping ? "Clique para completar a fala" : "Clique para continuar";
                if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Skip();
            }
            previous.interactable = !IsTransitioning && !ending && StepIndex > 0;
            next.interactable = !IsTransitioning && !ending;
            skip.interactable = !ending;
            portrait.anchoredPosition = new Vector2(0, Mathf.Sin(Time.unscaledTime * (dialogue.IsTyping ? 3 : 1.7f)) * 4);
        }

        private void LateUpdate()
        {
            if (!IsActive) return;
            FocusTarget = IsTransitioning ? null : owner.IntroductionTarget(StepIndex);
            Rect full = screen.rect;
            if (FocusTarget == null || !FocusTarget.gameObject.activeInHierarchy) {
                SetRect(shades[0], full);
                for(int i=1;i<4;i++) SetRect(shades[i], new Rect());
                foreach(var border in borders) border.gameObject.SetActive(false);
                return;
            }
            var corners = new Vector3[4]; FocusTarget.GetWorldCorners(corners);
            Canvas targetCanvas = FocusTarget.GetComponentInParent<Canvas>();
            Camera camera = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera;
            Vector2 min, max;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(screen,
                RectTransformUtility.WorldToScreenPoint(camera,corners[0]),null,out min);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(screen,
                RectTransformUtility.WorldToScreenPoint(camera,corners[2]),null,out max);
            Rect hole = Rect.MinMaxRect(Mathf.Max(full.xMin,min.x-10),Mathf.Max(full.yMin,min.y-10),
                Mathf.Min(full.xMax,max.x+10),Mathf.Min(full.yMax,max.y+10));
            SetRect(shades[0],Rect.MinMaxRect(full.xMin,full.yMin,hole.xMin,full.yMax));
            SetRect(shades[1],Rect.MinMaxRect(hole.xMax,full.yMin,full.xMax,full.yMax));
            SetRect(shades[2],Rect.MinMaxRect(hole.xMin,hole.yMax,hole.xMax,full.yMax));
            SetRect(shades[3],Rect.MinMaxRect(hole.xMin,full.yMin,hole.xMax,hole.yMin));
            foreach(var border in borders) border.gameObject.SetActive(true);
            SetRect(borders[0], new Rect(hole.xMin,hole.yMin,3,hole.height));
            SetRect(borders[1], new Rect(hole.xMax-3,hole.yMin,3,hole.height));
            SetRect(borders[2], new Rect(hole.xMin,hole.yMin,hole.width,3));
            SetRect(borders[3], new Rect(hole.xMin,hole.yMax-3,hole.width,3));
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent,false); return item.GetComponent<RectTransform>();
        }
        private static void Anchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin=min;rect.anchorMax=max;rect.pivot=new Vector2(.5f,.5f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        }
        private static void SetRect(RectTransform rect, Rect value)
        {
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
            rect.anchoredPosition=value.center;rect.sizeDelta=value.size;
        }
        private static UnityEngine.UI.Image Image(string name, Transform parent, Color32 color)
        {
            var rect=CreateRect(name,parent);rect.gameObject.AddComponent<CanvasRenderer>();
            var image=rect.gameObject.AddComponent<UnityEngine.UI.Image>();image.color=color;image.raycastTarget=false;
            return image;
        }
        private static TMP_Text Label(string name, Transform parent, TMP_FontAsset font, int size, Vector2 min, Vector2 max)
        {
            var rect=CreateRect(name,parent);var label=rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font=font;label.fontSize=size;label.color=new Color32(55,43,32,255);
            label.alignment=TextAlignmentOptions.TopLeft;label.raycastTarget=false;
            label.richText=false;Anchors(rect,min,max);return label;
        }
        private static UnityEngine.UI.Button Button(string name, Transform parent, string text, TMP_FontAsset font, Vector2 min, Vector2 max)
        {
            var image=Image(name,parent,new Color32(88,66,41,255));image.raycastTarget=true;
            Anchors(image.rectTransform,min,max);
            var button=image.gameObject.AddComponent<UnityEngine.UI.Button>();button.targetGraphic=image;
            button.navigation=new UnityEngine.UI.Navigation{mode=UnityEngine.UI.Navigation.Mode.None};
            if(text.Length>0) {
                var label=Label(name+"Label",image.transform,font,22,new Vector2(.04f,.1f),new Vector2(.96f,.9f));
                label.text=text;label.color=Color.white;label.alignment=TextAlignmentOptions.Center;
            }
            return button;
        }
    }
}
