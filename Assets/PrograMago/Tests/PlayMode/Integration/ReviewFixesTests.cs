using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PrograMago.Domain;
using PrograMago.Language;
using PrograMago.UnityIntegration;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PrograMago.Tests.Integration
{
    public class ReviewFixesTests
    {
        private string savePath;
        private byte[] save;
        private TMP_InputField input;
        private GameplayBootstrapper game;
        private float master, effects;
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private Component Editor {
            get {
                var type = typeof(GameplayBootstrapper).Assembly.GetType("PrograMago.UnityIntegration.CodeEditorSession");
                Assert.That(type, Is.Not.Null, "Editor precisa de historico por documento.");
                var component = input.GetComponent(type);
                Assert.That(component, Is.Not.Null);
                return component;
            }
        }
        private void Load(string key, string text) => Editor.GetType().GetMethod("LoadDocument").Invoke(Editor, new object[]{key,text});
        private bool Undo() => (bool)Editor.GetType().GetMethod("Undo").Invoke(Editor, null);

        private static Rect WorldRect(RectTransform rect)
        {
            var corners = new Vector3[4]; rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners.Min(c=>c.x),corners.Min(c=>c.y),corners.Max(c=>c.x),corners.Max(c=>c.y));
        }

        private GameObject Modal(string name) => Object.FindObjectsByType<Transform>(
            FindObjectsInactive.Include,FindObjectsSortMode.None).Single(item=>item.name==name && item.gameObject.scene==game.gameObject.scene).gameObject;

        private Component ValidationEffect()
        {
            var effect = typeof(GameplayBootstrapper).GetField("validationFeedback",Private)?.GetValue(game) as Component;
            Assert.That(effect,Is.Not.Null,"Feedback de validação deve estar salvo na cena.");
            return effect;
        }
        private static bool ValidationPlaying(Component effect) => (bool)effect.GetType().GetProperty("IsPlaying").GetValue(effect);

        [UnityTest] public IEnumerator ValidationFeedback_PlaysOnlyAfterSubmitAndKeepsEditorGeometry()
        {
            var effect = ValidationEffect();
            var feedback = GameObject.Find("FeedbackText").GetComponent<TMP_Text>();
            game.SourceCode = "public class Mago {}";
            yield return null;
            Assert.That(ValidationPlaying(effect),Is.False,"Carregar código não é uma validação.");
            var editor = input.GetComponent<RectTransform>();
            Vector2 position = editor.anchoredPosition, size = editor.rect.size;
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(ValidationPlaying(effect),Is.True);
            Assert.That(feedback.text,Is.EqualTo("Código validado!"));
            Assert.That(feedback.color.g,Is.GreaterThan(feedback.color.r));
            Assert.That(effect.GetComponent<UnityEngine.UI.Graphic>().raycastTarget,Is.False);
            Assert.That(editor.anchoredPosition,Is.EqualTo(position));
            Assert.That(editor.rect.size,Is.EqualTo(size));
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(ValidationPlaying(effect),Is.False);
            Assert.That(feedback.text,Is.Empty);
        }

        [UnityTest] public IEnumerator ValidationFeedback_ErrorCancelsSuccessWithoutBeingErasedLater()
        {
            var effect = ValidationEffect();
            var feedback = GameObject.Find("FeedbackText").GetComponent<TMP_Text>();
            game.SourceCode = "public class Bruxo {}";
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(ValidationPlaying(effect),Is.False,"Código inválido não pode produzir confirmação.");
            game.SourceCode = "public class Mago {}";
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(ValidationPlaying(effect),Is.True);
            game.HideVictory();
            game.ShowError(new Diagnostic("SYN001",new SourcePosition(0,1,1),"Token inesperado."));
            Assert.That(ValidationPlaying(effect),Is.False);
            string message = feedback.text;
            Assert.That(message,Is.Not.Empty.And.Not.EqualTo("Código validado!"));
            Assert.That(feedback.color.r,Is.GreaterThan(feedback.color.g));
            yield return new WaitForSecondsRealtime(1f);
            Assert.That(feedback.text,Is.EqualTo(message));
        }

        [UnityTest] public IEnumerator ValidationFeedback_EditingCancelsAndDoesNotRetriggerSuccess()
        {
            var effect = ValidationEffect();
            game.SourceCode = "public class Mago {}";
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(ValidationPlaying(effect),Is.True);
            game.HideVictory();
            input.text += " ";
            yield return null;
            Assert.That(ValidationPlaying(effect),Is.False);
            Assert.That(GameObject.Find("FeedbackText").GetComponent<TMP_Text>().text,Is.Empty);
        }

        [UnityTest] public IEnumerator ModalEntrance_BlocksClicksAndCompletesWithTimePaused()
        {
            float scale = Time.timeScale;
            try {
                Time.timeScale = 0;
                foreach (string name in new[] { "VictoryOverlay", "CombatDefeatOverlay" }) {
                    var root = Modal(name);
                    var card = root.transform.Find(name=="VictoryOverlay" ? "VictoryCard" : "CombatDefeatCard");
                    Vector3 original = card.localScale;
                    root.SetActive(true);
                    var group = root.GetComponent<CanvasGroup>();
                    Assert.That(group,Is.Not.Null,"O modal deve estar preparado na cena.");
                    Assert.That(group.alpha,Is.LessThan(.1f));
                    Assert.That(group.interactable,Is.False);
                    Assert.That(group.blocksRaycasts,Is.True);
                    Assert.That(card.localScale.x,Is.LessThan(original.x));
                    // Graphic.depth is assigned by the first render, before the next pointer event.
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    var pointer = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) {
                        position = new Vector2(Screen.width*.05f,Screen.height*.5f)
                    };
                    var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
                    UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
                    Assert.That(hits.Count,Is.GreaterThan(0));
                    Assert.That(hits[0].gameObject.transform.IsChildOf(root.transform),Is.True,name+" deve impedir cliques; atingido: "+hits[0].gameObject.name+"; depth="+root.GetComponent<UnityEngine.UI.Image>().depth+"; cull="+root.GetComponent<CanvasRenderer>().cull);
                    yield return new WaitForSecondsRealtime(.35f);
                    Assert.That(group.alpha,Is.EqualTo(1).Within(.001f));
                    Assert.That(group.interactable,Is.True);
                    Assert.That(Vector3.Distance(card.localScale,original),Is.LessThan(.001f));
                    root.SetActive(false);
                }
            } finally { Time.timeScale = scale; }
        }

        [UnityTest] public IEnumerator ModalEntrance_ReopenResetsAndVictoryUpdatesDoNotRestartIt()
        {
            var root = Modal("VictoryOverlay");
            var card = root.transform.Find("VictoryCard");
            Vector3 original = card.localScale;
            var content = new BattleVictoryContent("Vitória","Conquista","Revisão");
            game.ShowVictory(content,false,false);
            var group = root.GetComponent<CanvasGroup>();
            Assert.That(group,Is.Not.Null);
            yield return new WaitForSecondsRealtime(.35f);
            game.ShowVictory(content,false,false);
            Assert.That(group.alpha,Is.EqualTo(1).Within(.001f));
            Assert.That(group.interactable,Is.True);
            game.HideVictory();
            for(int i=0;i<2;i++) {
                game.ShowVictory(content,false,false);
                Assert.That(card.localScale.x/original.x,Is.InRange(.90f,.99f));
                game.HideVictory();
                Assert.That(Vector3.Distance(card.localScale,original),Is.LessThan(.001f));
                Assert.That(group.alpha,Is.EqualTo(1));
            }
            game.ShowVictory(content,false,false);
            yield return new WaitForSecondsRealtime(.35f);
            Assert.That(Vector3.Distance(card.localScale,original),Is.LessThan(.001f));
        }

        [UnityTest] public IEnumerator PixelLayout_CodeTabsFitAtReadableSizeWithPadding()
        {
            yield return null;
            for(int i=1;i<=3;i++) {
                var button=GameObject.Find("CodeBlockButton"+i).GetComponent<RectTransform>();
                var label=button.GetComponentInChildren<TMP_Text>();
                label.enableAutoSizing=false; label.fontSize=16; label.ForceMeshUpdate();
                Assert.That(label.rectTransform.rect.width-label.GetPreferredValues(label.text).x,
                    Is.GreaterThanOrEqualTo(16),label.text+" precisa de margem sem encolher a fonte.");
                if(i<3) Assert.That(WorldRect(button).xMax,Is.LessThan(WorldRect(GameObject.Find("CodeBlockButton"+(i+1)).GetComponent<RectTransform>()).xMin));
            }
        }

        [UnityTest] public IEnumerator PixelLayout_SidebarSeparatesTaskBookAndErrorsAcrossAllLessons()
        {
            var path=((LearningPathAsset)typeof(GameplayBootstrapper).GetField("learningPath",Private).GetValue(game)).ToDomain();
            var task=(TMP_Text)typeof(GameplayBootstrapper).GetField("objectiveText",Private).GetValue(game);
            var feedback=GameObject.Find("FeedbackText").GetComponent<TMP_Text>();
            var book=GameObject.Find("OpenGrimoireButton").GetComponent<RectTransform>();
            for(int i=0;i<path.Battles.Count;i++) {
                game.ShowBattle(path.Battles[i],i+1,path.Battles.Count);
                feedback.text="Mago · linha 6: Texto inesperado 'aaa' após ';'. Remova-o ou complete a declaração.";
                yield return null; yield return null;
                task.ForceMeshUpdate(); feedback.ForceMeshUpdate();
                Assert.That(task.preferredHeight,Is.LessThanOrEqualTo(task.rectTransform.rect.height+3),"Tarefa da fase "+(i+1));
                Assert.That(WorldRect(book).yMax,Is.LessThan(WorldRect(task.rectTransform).yMin),"Livro invade a tarefa na fase "+(i+1));
                Assert.That(WorldRect(book).yMin,Is.GreaterThan(WorldRect(feedback.rectTransform).yMax),"Livro invade o erro na fase "+(i+1));
                Assert.That(feedback.preferredHeight,Is.LessThanOrEqualTo(feedback.rectTransform.rect.height+3));
            }
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(WorldRect(book.Find("GrimoireBookIcon").GetComponent<RectTransform>()).yMin,
                Is.GreaterThan(WorldRect(feedback.rectTransform).yMax),"Animação não pode voltar à posição antiga.");
        }

        [UnityTest] public IEnumerator PixelLayout_MapTitlesFitAndHaveGapBelowStatus()
        {
            Assert.That(game.ToggleLevelMap(),Is.True);
            for(int i=0;i<240 && game.LevelMap==null;i++) yield return null;
            yield return null;
            for(int i=1;i<=9;i++) {
                var plate=GameObject.Find("PhaseTitle"+i).GetComponent<RectTransform>();
                var label=plate.GetComponentInChildren<TMP_Text>(); label.ForceMeshUpdate(true);
                Assert.That(label.GetPreferredValues(label.text,label.rectTransform.rect.width,999).y,
                    Is.LessThanOrEqualTo(label.rectTransform.rect.height+3),"Título da fase "+i);
                var status=GameObject.Find("PhaseStatus"+i).GetComponent<RectTransform>();
                Assert.That(plate.anchoredPosition.y+plate.rect.height*.5f,
                    Is.LessThanOrEqualTo(status.anchoredPosition.y-status.rect.height*.5f-4));
            }
            game.LevelMap.RequestClose();
            for(int i=0;i<240 && game.IsMapActive;i++) yield return null;
        }

        private Component Introduction()
        {
            Type type = typeof(GameplayBootstrapper).Assembly.GetType("PrograMago.UnityIntegration.GameIntroduction");
            Assert.That(type, Is.Not.Null, "O tutorial inicial deve existir.");
            var view = Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.None).Single();
            return (Component)view;
        }
        private T IntroValue<T>(string name) => (T)Introduction().GetType().GetProperty(name).GetValue(Introduction());
        private void IntroCall(string method) => Introduction().GetType().GetMethod(method).Invoke(Introduction(), null);
        private IEnumerator IntroReady()
        {
            for(int i=0; i<240 && IntroValue<bool>("IsTransitioning"); i++) yield return null;
            Assert.That(IntroValue<bool>("IsTransitioning"), Is.False);
        }
        private void IntroClick() => GameObject.Find("IntroductionClickSurface").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();

        [UnityTest] public IEnumerator Introduction_TransparentSurfaceKeepsEveryFocusAreaVisible()
        {
            GameObject.Find("IntroductionHelpButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return IntroReady();
            var surface = GameObject.Find("IntroductionClickSurface");
            var image = surface.GetComponent<UnityEngine.UI.Image>();
            Assert.That(image.color.a,Is.Zero,"A superfície de clique não pode pintar o jogo de marrom.");
            Assert.That(image.sprite,Is.Null);
            Assert.That(surface.GetComponent<UnityEngine.UI.Button>().transition,Is.EqualTo(UnityEngine.UI.Selectable.Transition.None));
            Assert.That(surface.GetComponent<ButtonJuice>(),Is.Null,"A área de tela inteira não é um botão visual.");
            Assert.That(surface.transform.localScale,Is.EqualTo(Vector3.one));
            foreach(var border in surface.GetComponentsInChildren<PaperPanelBorder>(true)) Assert.That(border.enabled,Is.False);
            for(int step=0;step<7;step++) {
                yield return null;
                if(step>0 && step<6) {
                    var target = IntroValue<RectTransform>("FocusTarget");
                    Assert.That(target,Is.Not.Null);
                    var canvas = target.GetComponentInParent<Canvas>();
                    var camera = canvas.renderMode==RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                    var point = RectTransformUtility.WorldToScreenPoint(camera,target.TransformPoint(target.rect.center));
                    for(int i=0;i<4;i++) {
                        var shade = GameObject.Find("IntroductionShade"+i).GetComponent<RectTransform>();
                        if(shade.rect.width<.1f || shade.rect.height<.1f) continue;
                        Assert.That(RectTransformUtility.RectangleContainsScreenPoint(shade,point),Is.False,
                            "O centro do alvo deve estar descoberto na etapa "+step);
                    }
                }
                if(step<6) { IntroClick(); IntroClick(); yield return IntroReady(); }
            }
            IntroCall("Skip"); yield return IntroReady();
        }

        [UnityTest] public IEnumerator Introduction_ReplayClickCompletesThenAdvancesAndSkipPreservesCode()
        {
            game.SourceCode = "public class Mago {";
            var help = GameObject.Find("IntroductionHelpButton");
            Assert.That(help, Is.Not.Null);
            help.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return IntroReady();
            Assert.That(IntroValue<bool>("IsActive"), Is.True);
            Assert.That(input.interactable, Is.False);
            var pointer = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) {
                position = new Vector2(Screen.width*.4f, Screen.height*.55f)
            };
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer,hits);
            Assert.That(hits.First().gameObject.name, Is.EqualTo("IntroductionClickSurface"));
            UnityEngine.EventSystems.ExecuteEvents.Execute(hits.First().gameObject,pointer,
                UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            Assert.That(IntroValue<int>("StepIndex"), Is.EqualTo(0));
            Assert.That(GameObject.Find("IntroductionDialogueText").GetComponent<TMP_Text>().maxVisibleCharacters,
                Is.GreaterThanOrEqualTo(180));
            IntroClick(); yield return IntroReady();
            Assert.That(IntroValue<int>("StepIndex"), Is.EqualTo(1));
            IntroCall("Skip"); yield return IntroReady(); yield return null;
            Assert.That(IntroValue<bool>("IsActive"), Is.False);
            Assert.That(input.interactable, Is.True);
            Assert.That(input.text, Is.EqualTo("public class Mago {"));
            help.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); yield return IntroReady();
            Assert.That(IntroValue<int>("StepIndex"), Is.EqualTo(0));
            IntroCall("Skip"); yield return IntroReady();
        }

        [UnityTest] public IEnumerator Introduction_VisitsRealBookHintsAndMapWithoutRevealingHints()
        {
            Assert.That(GameObject.Find("IntroductionHelpButton"), Is.Not.Null);
            GameObject.Find("IntroductionHelpButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return IntroReady();
            for(int step=0; step<7; step++)
            {
                Assert.That(IntroValue<int>("StepIndex"), Is.EqualTo(step));
                if(step==3 || step==4) {
                    Assert.That(game.IsGrimoireActive, Is.True);
                    Assert.That(GameObject.Find("IntroductionClickSurface").GetComponentInParent<Canvas>().enabled, Is.True);
                    Assert.That(IntroValue<RectTransform>("FocusTarget"), Is.Not.Null);
                }
                if(step==5) Assert.That(game.IsGrimoireActive, Is.False);
                IntroClick(); IntroClick(); yield return IntroReady();
            }
            Assert.That(IntroValue<bool>("IsActive"), Is.False);
            var saved = JsonUtility.FromJson<PhaseOneSaveData>(File.ReadAllText(savePath));
            Assert.That(saved.revealedHintCounts.All(count => count==0), Is.True);
            Assert.That(saved.attemptCounts.All(count => count==0), Is.True);
        }

        [UnityTest] public IEnumerator Introduction_NewJourneySurvivesMapAndCompletionIsRemembered()
        {
            SceneManager.LoadScene("MenuScene"); yield return null; yield return null;
            var menu = Object.FindFirstObjectByType<MainMenuView>();
            menu.RequestNewJourney(); menu.ConfirmNewJourney();
            for(int i=0;i<240 && Object.FindFirstObjectByType<LevelMapView>()==null;i++) yield return null;
            var map = Object.FindFirstObjectByType<LevelMapView>(); Assert.That(map, Is.Not.Null);
            yield return null;
            Assert.That(map.SelectPhase(0), Is.True); map.AdvanceTravel(30);
            for(int i=0;i<240 && SceneManager.GetActiveScene().name!="MainScene";i++) yield return null;
            yield return null; yield return null;
            game = Object.FindFirstObjectByType<GameplayBootstrapper>();
            Assert.That(IntroValue<bool>("IsActive"), Is.True);
            IntroCall("Skip"); yield return IntroReady();
            SceneManager.LoadScene("MainScene"); yield return null; yield return null;
            game = Object.FindFirstObjectByType<GameplayBootstrapper>();
            Assert.That(IntroValue<bool>("IsActive"), Is.False);
        }

        [UnityTest] public IEnumerator Introduction_SkipDuringBookOpeningClosesBookAndRestoresInput()
        {
            Assert.That(GameObject.Find("IntroductionHelpButton"), Is.Not.Null);
            GameObject.Find("IntroductionHelpButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return IntroReady();
            for(int step=0;step<3;step++) { IntroClick(); IntroClick(); if(step<2) yield return IntroReady(); }
            Assert.That(IntroValue<int>("StepIndex"), Is.EqualTo(3));
            IntroCall("Skip"); yield return IntroReady();
            Assert.That(IntroValue<bool>("IsActive"), Is.False);
            Assert.That(game.IsGrimoireActive, Is.False);
            Assert.That(input.interactable, Is.True);
        }

        [UnitySetUp] public IEnumerator SetUp()
        {
            savePath = Path.Combine(Application.persistentDataPath, "programago-phase1.json");
            save = File.Exists(savePath) ? File.ReadAllBytes(savePath) : null;
            if (save != null) File.Delete(savePath);
            master = GameAudioSettings.Master; effects = GameAudioSettings.Effects;
            GameAudioSettings.Set(GameAudioSettings.MasterKey, 1);
            GameAudioSettings.Set(GameAudioSettings.EffectsKey, 1);
            SceneManager.LoadScene("MainScene"); yield return null; yield return null;
            game = Object.FindFirstObjectByType<GameplayBootstrapper>();
            input = GameObject.Find("CodeInput").GetComponent<TMP_InputField>();
            foreach(var source in GameAudio.Instance.GetComponentsInChildren<AudioSource>()) if(!source.loop) source.Stop();
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            if(game != null) Object.Destroy(game.gameObject);
            yield return null;
            if(save == null) { if(File.Exists(savePath)) File.Delete(savePath); }
            else File.WriteAllBytes(savePath,save);
            GameAudioSettings.Set(GameAudioSettings.MasterKey, master);
            GameAudioSettings.Set(GameAudioSettings.EffectsKey, effects);
        }
        private float RenderedScaleAt(int offset)
        {
            TMP_TextInfo info = input.textComponent.textInfo;
            TMP_CharacterInfo glyph = info.characterInfo.Take(info.characterCount)
                .Single(c => c.index == offset && c.isVisible);
            Vector3[] vertices = info.meshInfo[glyph.materialReferenceIndex].vertices;
            return (vertices[glyph.vertexIndex + 2].x - vertices[glyph.vertexIndex + 1].x) /
                (glyph.vertex_TR.position.x - glyph.vertex_TL.position.x);
        }

        private Component ElementalParticles()
        {
            Type type = typeof(GameplayBootstrapper).Assembly.GetType("PrograMago.UnityIntegration.CodeElementalParticles");
            Assert.That(type, Is.Not.Null, "Partículas elementais precisam acompanhar o texto.");
            Component component = input.GetComponentInChildren(type, true);
            Assert.That(component, Is.Not.Null);
            return component;
        }

        private int ParticleCount() => (int)ElementalParticles().GetType().GetProperty("ActiveParticleCount")
            .GetValue(ElementalParticles());

        private float LetterY(int index)
        {
            TMP_CharacterInfo glyph = input.textComponent.textInfo.characterInfo[index];
            return input.textComponent.textInfo.meshInfo[glyph.materialReferenceIndex].vertices[glyph.vertexIndex].y;
        }

        [UnityTest] public IEnumerator ElementalNames_ColorsAndContinuousMovementPreserveTextAndLayout()
        {
            const string source = "Piromante Eletromante Hidromante";
            Load("elements", source); yield return null; yield return null;
            Color32 fire = SyntaxColorAt(0), lightning = SyntaxColorAt(source.IndexOf("Eletromante", StringComparison.Ordinal)),
                water = SyntaxColorAt(source.IndexOf("Hidromante", StringComparison.Ordinal));
            Assert.That(fire.r, Is.GreaterThan(fire.g * 2));
            Assert.That(lightning.r, Is.GreaterThan(lightning.b + 80));
            Assert.That(lightning.g, Is.GreaterThan(lightning.b + 60));
            Assert.That(water.b, Is.GreaterThan(water.r + 80));
            float y = LetterY(0);
            int caret = input.stringPosition;
            yield return new WaitForSecondsRealtime(.23f);
            Assert.That(Mathf.Abs(LetterY(0) - y), Is.GreaterThan(.01f));
            for (int i = 0; i < 35; i++) input.textComponent.ForceMeshUpdate();
            for (int i = 0; i < input.textComponent.textInfo.characterCount; i++) {
                var glyph = input.textComponent.textInfo.characterInfo[i];
                if (glyph.isVisible)
                    Assert.That(Mathf.Abs(LetterY(i) - glyph.vertex_BL.position.y), Is.LessThan(input.textComponent.fontSize * .15f));
            }
            Assert.That(input.text, Is.EqualTo(source));
            Assert.That(input.stringPosition, Is.EqualTo(caret));
            Assert.That(input.textComponent.textInfo.lineCount, Is.EqualTo(1));
            Assert.That(ParticleCount(), Is.GreaterThan(0));
        }

        [UnityTest] public IEnumerator ElementalNames_ParticlesAreClippedBoundedAndClearOnDocumentSwitch()
        {
            Load("many-elements", string.Join(" ", Enumerable.Repeat("Piromante Eletromante Hidromante", 70)));
            yield return null; yield return null;
            var graphic = (UnityEngine.UI.MaskableGraphic)ElementalParticles();
            Assert.That(graphic.raycastTarget, Is.False);
            Assert.That(graphic.maskable, Is.True);
            Assert.That(graphic.transform.IsChildOf(input.textViewport), Is.True);
            Assert.That(ParticleCount(), Is.InRange(1, 64));
            Load("plain", "public class Mago {}"); yield return null; yield return null;
            Assert.That(ParticleCount(), Is.EqualTo(0));
            Assert.That(graphic.canvasRenderer.GetMesh().vertexCount, Is.EqualTo(0));
            Load("not-elements", "\"Piromante\" // Eletromante\nHidromanteExtra");
            yield return null; yield return null;
            Assert.That(ParticleCount(), Is.EqualTo(0));
            Assert.That(SyntaxColorAt(1), Is.EqualTo(new Color32(36, 109, 43, 255)));
        }

        [UnityTest] public IEnumerator ElementalNames_OffscreenNamesEmitOnlyAfterScrolling()
        {
            Load("offscreen-element", string.Concat(Enumerable.Repeat("linha\n", 90)) + "Hidromante");
            input.verticalScrollbar.value = 0; yield return null; yield return null;
            Assert.That(ParticleCount(), Is.EqualTo(0));
            input.verticalScrollbar.value = 1; yield return null; yield return null;
            Assert.That(ParticleCount(), Is.GreaterThan(0));
        }

        [UnityTest] public IEnumerator ElementalNames_ParticlesVisitAllFourSidesAcrossLifetimes()
        {
            foreach (string name in new[] { "Piromante", "Eletromante", "Hidromante" })
            {
                Load("perimeter-" + name, "\n    " + name + "\n");
                yield return null; yield return null;
                bool above = false, below = false, left = false, right = false;
                for (int sample = 0; sample < 24; sample++)
                {
                    TMP_TextInfo info = input.textComponent.textInfo;
                    var first = info.characterInfo.Take(info.characterCount).Single(c => c.index == 5);
                    var last = info.characterInfo.Take(info.characterCount).Single(c => c.index == 5 + name.Length - 1);
                    var graphic = (UnityEngine.UI.MaskableGraphic)ElementalParticles();
                    Bounds bounds = graphic.canvasRenderer.GetMesh().bounds;
                    below |= bounds.min.y < first.descender;
                    above |= bounds.max.y > first.ascender;
                    left |= bounds.min.x < first.bottomLeft.x;
                    right |= bounds.max.x > last.topRight.x;
                    Assert.That(ParticleCount(), Is.EqualTo(4));
                    yield return new WaitForSecondsRealtime(.2f);
                }
                Assert.That(above && below && left && right, Is.True, name + " deve percorrer o contorno ao longo do tempo.");
            }
        }

        [UnityTest] public IEnumerator ElementalNames_ParticlesRespawnElsewhereAndFadeBetweenLifetimes()
        {
            Load("particle-lifetimes", "\n    Piromante\n");
            yield return null; yield return null;
            var graphic = (UnityEngine.UI.MaskableGraphic)ElementalParticles();
            float minX = float.MaxValue, maxX = float.MinValue;
            int minAlpha = 255, maxAlpha = 0;
            for (int sample = 0; sample < 24; sample++)
            {
                Mesh mesh = graphic.canvasRenderer.GetMesh();
                // Follow the first particle, rather than the combined emitter bounds.
                minX = Mathf.Min(minX, mesh.vertices[0].x);
                maxX = Mathf.Max(maxX, mesh.vertices[0].x);
                minAlpha = Mathf.Min(minAlpha, mesh.colors32[0].a);
                maxAlpha = Mathf.Max(maxAlpha, mesh.colors32[0].a);
                yield return new WaitForSecondsRealtime(.15f);
            }
            TMP_TextInfo info = input.textComponent.textInfo;
            float width = info.characterInfo[13].topRight.x - info.characterInfo[5].bottomLeft.x;
            Assert.That(maxX - minX, Is.GreaterThan(width * .45f), "O novo nascimento deve mudar de local, não oscilar num ponto fixo.");
            Assert.That(minAlpha, Is.LessThan(90), "A partícula precisa desaparecer entre ciclos.");
            Assert.That(maxAlpha, Is.GreaterThan(140), "A partícula precisa voltar a aparecer.");
        }

        [UnityTest] public IEnumerator ElementalNames_CompletingNameCoexistsWithPopAndUndoRemovesEffects()
        {
            yield return FocusCode("Piromant¦"); TypeCharacter('e', KeyCode.E);
            Assert.That(RenderedScaleAt(8), Is.InRange(.7f, 1.15f));
            yield return new WaitForSecondsRealtime(.22f);
            Assert.That(ParticleCount(), Is.GreaterThan(0));
            Assert.That(input.text, Is.EqualTo("Piromante"));
            Assert.That(input.stringPosition, Is.EqualTo(9));
            Assert.That(Undo(), Is.True); yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("Piromant"));
            Assert.That(ParticleCount(), Is.EqualTo(0));
            Assert.That(RenderedScaleAt(0), Is.EqualTo(1).Within(.001f));
        }

        private void TypeCharacter(char character, KeyCode key)
        {
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = key, character = character });
            input.ForceLabelUpdate(); input.textComponent.ForceMeshUpdate();
        }

        [UnityTest] public IEnumerator TypingPop_PixelCodeIsMonospacedAndIncludesPortugueseAndCodeSymbols()
        {
            Load("font", "public class Mago {}\náéíóúãõâêôç ÁÉÍÓÚÃÕÂÊÔÇ 0O1lI []();!=\"");
            yield return null; yield return null;
            TMP_FontAsset font = input.textComponent.font;
            Assert.That(font.faceInfo.familyName, Does.Contain("Pixel Code"));
            Assert.That(font.HasCharacters("áéíóúãõâêôç ÁÉÍÓÚÃÕÂÊÔÇ {}[]();!=\"0O1lI", out var missing),
                Is.True, "Caracteres ausentes: " + new string(missing.ToArray()));
            Assert.That(input.textComponent.GetPreferredValues("mmmm").x,
                Is.EqualTo(input.textComponent.GetPreferredValues("iiii").x).Within(.01f));
            Assert.That(LineNumbers().All(t => t.font == font), Is.True);
        }

        [UnityTest] public IEnumerator TypingPop_NativeLetterPopsThenSettlesWithoutMovingCaretOrOldLetters()
        {
            yield return FocusCode("publ¦");
            float oldX = input.textComponent.textInfo.characterInfo[0].origin;
            TypeCharacter('i', KeyCode.I);
            Assert.That(RenderedScaleAt(4), Is.InRange(.7f, .95f));
            Assert.That(RenderedScaleAt(0), Is.EqualTo(1).Within(.001f));
            Assert.That(input.stringPosition, Is.EqualTo(5));
            TypeCharacter('c', KeyCode.C);
            Assert.That(input.text, Is.EqualTo("public"));
            Assert.That(RenderedScaleAt(5), Is.InRange(.7f, .95f));
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(116, 36, 173, 255)));
            Assert.That(input.textComponent.textInfo.characterInfo[0].origin, Is.EqualTo(oldX));
            input.textComponent.ForceMeshUpdate(); input.textComponent.ForceMeshUpdate();
            Assert.That(RenderedScaleAt(5), Is.InRange(.7f, 1.13f), "Rebuild não deve acumular escala.");
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(RenderedScaleAt(4), Is.EqualTo(1).Within(.001f));
            Assert.That(RenderedScaleAt(5), Is.EqualTo(1).Within(.001f));
            Assert.That(input.stringPosition, Is.EqualTo(6));
        }

        [UnityTest] public IEnumerator TypingPop_InsertionAndSelectionAnimateOnlyInsertedCharacter()
        {
            yield return FocusCode("ab¦cd"); TypeCharacter('x', KeyCode.X);
            Assert.That(input.text, Is.EqualTo("abxcd"));
            Assert.That(RenderedScaleAt(2), Is.InRange(.7f, .95f));
            Assert.That(RenderedScaleAt(3), Is.EqualTo(1).Within(.001f));
            yield return FocusCode("abZZ¦cd");
            input.selectionStringAnchorPosition = 2;
            input.selectionStringFocusPosition = 4;
            input.ForceLabelUpdate(); yield return null;
            TypeCharacter('x', KeyCode.X);
            Assert.That(input.text, Is.EqualTo("abxcd"));
            Assert.That(RenderedScaleAt(2), Is.InRange(.7f, .95f));
            Assert.That(RenderedScaleAt(3), Is.EqualTo(1).Within(.001f));
        }

        [UnityTest] public IEnumerator TypingPop_PasteUndoLoadAndSilentReplacementNeverAnimateOldText()
        {
            yield return FocusCode("ab¦"); TypeCharacter('x', KeyCode.X);
            Assert.That(RenderedScaleAt(2), Is.LessThan(1));
            Assert.That(Undo(), Is.True); input.textComponent.ForceMeshUpdate();
            Assert.That(input.text, Is.EqualTo("ab"));
            Assert.That(RenderedScaleAt(0), Is.EqualTo(1).Within(.001f));
            string previousClipboard = GUIUtility.systemCopyBuffer;
            try
            {
                GUIUtility.systemCopyBuffer = "public class Mago {}";
                input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.V, modifiers = EventModifiers.Control });
                input.ForceLabelUpdate(); input.textComponent.ForceMeshUpdate();
                Assert.That(input.text, Does.Contain("public class Mago {}"));
                for (int i = 0; i < input.text.Length; i++)
                    if (!char.IsWhiteSpace(input.text[i])) Assert.That(RenderedScaleAt(i), Is.EqualTo(1).Within(.001f));
            }
            finally { GUIUtility.systemCopyBuffer = previousClipboard; }
            Load("other-pop", "public class Mago {}"); input.textComponent.ForceMeshUpdate();
            Assert.That(RenderedScaleAt(0), Is.EqualTo(1).Within(.001f));
            input.SetTextWithoutNotify("private int vida;"); yield return null; yield return null;
            Assert.That(RenderedScaleAt(0), Is.EqualTo(1).Within(.001f));
            yield return FocusCode("ab¦"); TypeCharacter('x', KeyCode.X);
            input.SetTextWithoutNotify("mmmmmmmm");
            input.ForceLabelUpdate(); input.textComponent.ForceMeshUpdate();
            for (int i = 0; i < input.text.Length; i++)
                Assert.That(RenderedScaleAt(i), Is.EqualTo(1).Within(.001f), "Texto substituído não deve reutilizar a geometria antiga.");
        }

        [UnityTest] public IEnumerator TypingPop_SilentReplacementDuringAnimationUsesNewLayoutImmediately()
        {
            yield return FocusCode("ab\n¦"); TypeCharacter('x', KeyCode.X);
            input.SetTextWithoutNotify("mmmmmmmm");
            input.ForceLabelUpdate(); input.textComponent.ForceMeshUpdate();
            TMP_TextInfo info = input.textComponent.textInfo;
            foreach (TMP_CharacterInfo glyph in info.characterInfo.Take(info.characterCount).Where(c => c.isVisible))
                Assert.That(info.meshInfo[glyph.materialReferenceIndex].vertices[glyph.vertexIndex],
                    Is.EqualTo(glyph.vertex_BL.position), "A geometria antiga não pode reaparecer no novo documento.");
        }

        private UnityEngine.UI.Image ErrorBand()
        {
            Transform band = input.textViewport.Find("CodeErrorLine");
            Assert.That(band, Is.Not.Null, "O editor deve criar a faixa da linha com erro.");
            return band.GetComponent<UnityEngine.UI.Image>();
        }

        private void ReportError(int offset)
        {
            game.ShowError(new Diagnostic("TEST001", new SourcePosition(offset, 1, 1), "Erro de teste."));
        }

        private void AssertErrorRow(int visualRow)
        {
            var band = ErrorBand();
            Assert.That(band.gameObject.activeSelf, Is.True);
            Assert.That(band.raycastTarget, Is.False);
            Assert.That(band.color.r, Is.GreaterThan(band.color.g * 2));
            Assert.That(band.color.a, Is.InRange(.1f, .3f));
            TMP_LineInfo line = input.textComponent.textInfo.lineInfo[visualRow];
            var corners = new Vector3[4]; band.rectTransform.GetWorldCorners(corners);
            float baseline = input.textComponent.transform.TransformPoint(new Vector3(0, line.baseline, 0)).y;
            Assert.That(baseline, Is.InRange(corners[0].y, corners[1].y));
            TMP_Text number = LineNumbers().Single(t => t.text == (visualRow + 1).ToString());
            Assert.That(number.color.r, Is.GreaterThan(number.color.g * 2));
            AssertNumberBaseline(number, visualRow);
        }

        [UnityTest] public IEnumerator ErrorLine_InvalidSubmissionHighlightsReportedRowAndSuccessClears()
        {
            game.SourceCode = "public class Mago {\n    §\n}";
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null; yield return null;
            AssertErrorRow(1);
            Assert.That(input.text, Is.EqualTo("public class Mago {\n    §\n}"));
            game.SourceCode = "public class Mago {}";
            GameObject.Find("BattleButton").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
        }

        [UnityTest] public IEnumerator ErrorLine_WrappedPositionTracksResizeAndPreservesSyntax()
        {
            string source = "public " + string.Join(" ", Enumerable.Repeat("palavra", 90));
            game.SourceCode = source;
            int offset = source.Length - 10;
            ReportError(offset); yield return null; yield return null;
            int row = input.textComponent.textInfo.characterInfo.Take(input.textComponent.textInfo.characterCount)
                .Last(c => c.index <= offset).lineNumber;
            Assert.That(row, Is.GreaterThan(0));
            AssertErrorRow(row);
            TMP_Text feedback = GameObject.Find("FeedbackText").GetComponent<TMP_Text>();
            Assert.That(feedback.text, Does.StartWith($"Mago · linha {row + 1}:"));
            input.textViewport.offsetMax -= new Vector2(240, 0);
            yield return null; yield return null;
            int resized = input.textComponent.textInfo.characterInfo.Take(input.textComponent.textInfo.characterCount)
                .Last(c => c.index <= offset).lineNumber;
            Assert.That(resized, Is.GreaterThan(row));
            AssertErrorRow(resized);
            Assert.That(feedback.text, Does.StartWith($"Mago · linha {resized + 1}:"));
            Assert.That(feedback.richText, Is.False, "Trechos do código devem aparecer literalmente.");
            Assert.That(input.text, Is.EqualTo(source));
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(116, 36, 173, 255)));
        }

        [UnityTest] public IEnumerator ErrorLine_DiagnosticInAnotherBlockOpensCorrectDocument()
        {
            game.SourceCode = "public class Mago {}";
            typeof(GameplayBootstrapper).GetMethod("SelectCodeBlock", Private).Invoke(game, new object[] { 1 });
            game.SourceCode = "public class Inimigo {\n    @\n}";
            typeof(GameplayBootstrapper).GetMethod("SelectCodeBlock", Private).Invoke(game, new object[] { 0 });
            ReportError(game.SourceCode.IndexOf('@'));
            yield return null; yield return null;
            Assert.That(input.text, Does.StartWith("public class Inimigo"));
            AssertErrorRow(1);
        }

        [UnityTest] public IEnumerator ErrorLine_ClearEditSilentReplacementUndoAndDocumentSwitchRemoveStaleMark()
        {
            game.SourceCode = "public class Mago {}";
            ReportError(0); yield return null; yield return null; AssertErrorRow(0);
            game.Clear(); yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
            ReportError(0); yield return null;
            input.text += " "; yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
            ReportError(0); yield return null;
            input.SetTextWithoutNotify("public class Mago { }"); yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
            game.SourceCode = "public class Mago {}"; input.text += " ";
            ReportError(0); yield return null;
            Assert.That(Undo(), Is.True); yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
            ReportError(0); yield return null;
            Load("other", input.text); yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False, "Mesmo texto em outro documento não deve herdar o erro.");
            game.ShowError(null); yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.False);
        }

        [UnityTest] public IEnumerator ErrorLine_EmptyAndTrailingNewlineEofHaveVisibleRows()
        {
            game.SourceCode = ""; ReportError(0); yield return null; yield return null;
            Assert.That(ErrorBand().gameObject.activeSelf, Is.True);
            game.SourceCode = "public class Mago {\r\n";
            ReportError(game.SourceCode.Length); yield return null; yield return null;
            AssertErrorRow(1);
        }

        [UnityTest] public IEnumerator ErrorLine_OffscreenErrorScrollsIntoViewAndBandFollowsScroll()
        {
            string source = string.Join("\n", Enumerable.Repeat("// linha", 100));
            game.SourceCode = source; yield return null; yield return null;
            ReportError(source.Length - 1); yield return null; yield return null;
            Assert.That(input.verticalScrollbar.value, Is.GreaterThan(.8f));
            AssertErrorRow(99);
            input.verticalScrollbar.value = 0; yield return null; yield return null;
            var corners = new Vector3[4]; ErrorBand().rectTransform.GetWorldCorners(corners);
            var viewport = new Vector3[4]; input.textViewport.GetWorldCorners(viewport);
            Assert.That(corners[1].y, Is.LessThan(viewport[0].y));
            input.verticalScrollbar.value = 1; yield return null; yield return null;
            AssertErrorRow(99);
        }

        private Color32 SyntaxColorAt(int offset)
        {
            input.textComponent.ForceMeshUpdate();
            TMP_TextInfo info = input.textComponent.textInfo;
            TMP_CharacterInfo glyph = info.characterInfo.Take(info.characterCount)
                .Single(c => c.index == offset && c.isVisible);
            return info.meshInfo[glyph.materialReferenceIndex].colors32[glyph.vertexIndex];
        }

        [UnityTest] public IEnumerator SyntaxColors_KeywordsTypesLiteralsAndCommentsUseReadableDistinctColors()
        {
            const string source = "public class Mago {\n    private int vida = 5;\n    String nome = \"public\"; // class\n}";
            Load("colors", source); yield return null; yield return null;
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(116, 36, 173, 255)));
            Assert.That(SyntaxColorAt(source.IndexOf("int", StringComparison.Ordinal)), Is.EqualTo(new Color32(0, 104, 130, 255)));
            Assert.That(SyntaxColorAt(source.IndexOf('5')), Is.EqualTo(new Color32(154, 64, 5, 255)));
            Assert.That(SyntaxColorAt(source.LastIndexOf("public", StringComparison.Ordinal)), Is.EqualTo(new Color32(36, 109, 43, 255)));
            Assert.That(SyntaxColorAt(source.LastIndexOf("class", StringComparison.Ordinal)), Is.EqualTo(new Color32(98, 93, 80, 255)));
            Assert.That(SyntaxColorAt(source.IndexOf("vida", StringComparison.Ordinal)), Is.EqualTo((Color32)input.textComponent.color));
            Assert.That(input.text, Is.EqualTo(source));
            Assert.That(input.richText || input.textComponent.richText, Is.False);
        }

        [UnityTest] public IEnumerator SyntaxColors_RefreshAfterNativeTypingUndoSwitchAndSilentReplacement()
        {
            yield return FocusCode("publ¦");
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.I, character = 'i' });
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.C, character = 'c' });
            // ProcessEvent only handles KeyPressed; the native OnUpdateSelected also updates the label.
            input.ForceLabelUpdate();
            yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("public"));
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(116, 36, 173, 255)));
            Assert.That(Undo(), Is.True); yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("publ"));
            Assert.That(SyntaxColorAt(0), Is.EqualTo((Color32)input.textComponent.color));
            Load("other", "String nome;"); yield return null; yield return null;
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(0, 104, 130, 255)));
            input.SetTextWithoutNotify("private int vida;"); yield return null; yield return null;
            Assert.That(SyntaxColorAt(0), Is.EqualTo(new Color32(116, 36, 173, 255)));
            Load("indent", "publ"); yield return null; yield return null;
            Assert.That(SyntaxColorAt(0), Is.EqualTo((Color32)input.textComponent.color));
        }

        [UnityTest] public IEnumerator SyntaxColors_FollowScrolledTextAndKeepLineNumberStyle()
        {
            string source = string.Join("\n", Enumerable.Repeat("// public\npublic int vida = 5;", 50));
            Load("long-colors", source); yield return null; yield return null;
            input.verticalScrollbar.value = 1; yield return null; yield return null;
            Assert.That(SyntaxColorAt(source.LastIndexOf("public", StringComparison.Ordinal)), Is.EqualTo(new Color32(116, 36, 173, 255)));
            Assert.That(SyntaxColorAt(source.LastIndexOf("// public", StringComparison.Ordinal) + 3), Is.EqualTo(new Color32(98, 93, 80, 255)));
            Assert.That(LineNumbers().All(t => ((Color32)t.color).Equals(new Color32(105, 87, 58, 255))), Is.True);
            Assert.That(input.text, Is.EqualTo(source));
        }

        private IEnumerator FocusCode(string markedSource)
        {
            int caret = markedSource.IndexOf('¦');
            Load("indent", markedSource.Remove(caret, 1));
            input.ActivateInputField();
            yield return null; yield return null;
            input.stringPosition = caret;
            input.selectionStringAnchorPosition = caret;
            input.ForceLabelUpdate();
            yield return null;
        }

        [UnityTest] public IEnumerator AutoIndent_EnterInsideBracesPositionsCaretAndUndoesInOneStep()
        {
            yield return FocusCode("public class Mago {¦}");
            int before = input.stringPosition;
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Return, character = '\n' });
            yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("public class Mago {\n    \n}"));
            Assert.That(input.stringPosition, Is.EqualTo(before + 5));
            Assert.That(input.isFocused, Is.True);
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1", "2", "3" }));
            Assert.That(Undo(), Is.True);
            Assert.That(input.text, Is.EqualTo("public class Mago {}"));
            Assert.That(input.stringPosition, Is.EqualTo(before));
            Assert.That(Undo(), Is.False);
        }

        [UnityTest] public IEnumerator AutoIndent_KeypadEnterRespectsNestedBlocksAndImmediateTyping()
        {
            yield return FocusCode("class Mago {\n    void atacar() {\n        if (ativo) {¦");
            string before = input.text;
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.KeypadEnter, character = '\n' });
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.X, character = 'x' });
            yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo(before + "\n            x"));
            Assert.That(input.stringPosition, Is.EqualTo(input.text.Length));
            Assert.That(Undo(), Is.True);
            Assert.That(input.text, Is.EqualTo(before + "\n            "));
            Assert.That(Undo(), Is.True);
            Assert.That(input.text, Is.EqualTo(before));
        }

        [UnityTest] public IEnumerator AutoIndent_EnterReplacesSelectionAndUndoRestoresItsRange()
        {
            yield return FocusCode("public class Mago {¦remover}");
            int start = input.stringPosition;
            input.selectionStringFocusPosition = start + "remover".Length;
            yield return null;
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Return, character = '\n' });
            yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("public class Mago {\n    \n}"));
            Assert.That(Undo(), Is.True);
            Assert.That(input.text, Is.EqualTo("public class Mago {remover}"));
            Assert.That(input.selectionStringAnchorPosition, Is.EqualTo(start));
            Assert.That(input.selectionStringFocusPosition, Is.EqualTo(start + "remover".Length));
        }

        [UnityTest] public IEnumerator AutoIndent_ElseOpensANewBodyAtTheSameHierarchy()
        {
            yield return FocusCode("class Mago {\n    void atacar() {\n        if (ativo) {\n        } else {¦}");
            input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Return, character = '\n' });
            yield return null; yield return null;
            Assert.That(input.text, Is.EqualTo("class Mago {\n    void atacar() {\n        if (ativo) {\n        } else {\n            \n        }"));
        }

        [UnityTest] public IEnumerator AutoIndent_PastingAndReadOnlyPreserveNativeBehavior()
        {
            yield return FocusCode("¦");
            string previousClipboard = GUIUtility.systemCopyBuffer;
            const string pasted = "class Mago {\n  // preservar dois espaços\n}";
            try
            {
                GUIUtility.systemCopyBuffer = pasted;
                input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.V, modifiers = EventModifiers.Control });
                yield return null; yield return null;
                Assert.That(input.text, Is.EqualTo(pasted));
                input.readOnly = true;
                input.ProcessEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Return, character = '\n' });
                yield return null;
                Assert.That(input.text, Is.EqualTo(pasted));
            }
            finally { GUIUtility.systemCopyBuffer = previousClipboard; input.readOnly = false; }
        }

        private TMP_Text[] LineNumbers()
        {
            Transform gutter = input.transform.Find("CodeLineNumbers");
            Assert.That(gutter, Is.Not.Null, "O editor precisa de uma coluna independente de numeração.");
            Assert.That(gutter.GetComponent<RectMask2D>(), Is.Not.Null);
            return gutter.GetComponentsInChildren<TMP_Text>();
        }

        private void AssertNumberBaseline(TMP_Text number, int visualLine)
        {
            input.textComponent.ForceMeshUpdate();
            number.ForceMeshUpdate();
            float expected = input.textComponent.transform.TransformPoint(
                new Vector3(0, input.textComponent.textInfo.lineInfo[visualLine].baseline, 0)).y;
            float actual = number.transform.TransformPoint(
                new Vector3(0, number.textInfo.lineInfo[0].baseline, 0)).y;
            Assert.That(actual, Is.EqualTo(expected).Within(.5f), "Número " + number.text);
        }

        [UnityTest] public IEnumerator LineNumbers_CountEmptyLinesAndTrailingNewlineWithoutChangingCode()
        {
            Load("empty", ""); yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1" }));
            const string source = "public class Mago {\n\n}\n";
            Load("mago", source); yield return null; yield return null;
            TMP_Text[] numbers = LineNumbers();
            Assert.That(numbers.Select(t => t.text), Is.EqualTo(new[] { "1", "2", "3", "4" }));
            Assert.That(input.text, Is.EqualTo(source));
            Assert.That(numbers.All(t => !t.raycastTarget), Is.True);
            for (int i = 0; i < numbers.Length; i++) AssertNumberBaseline(numbers[i], i);
        }

        [UnityTest] public IEnumerator LineNumbers_WrappedCodeNumbersEveryVisualLine()
        {
            string source = "// " + string.Join(" ", Enumerable.Repeat("palavra", 30)) + "\nfim";
            Load("wrapped", source); yield return null; yield return null;
            TMP_Text[] numbers = LineNumbers();
            Assert.That(input.textComponent.textInfo.lineCount, Is.GreaterThan(2));
            Assert.That(numbers.Select(t => t.text), Is.EqualTo(
                Enumerable.Range(1, input.textComponent.textInfo.lineCount).Select(n => n.ToString())));
            for (int i = 0; i < numbers.Length; i++) AssertNumberBaseline(numbers[i], i);
            Assert.That(input.text, Is.EqualTo(source));
        }

        [UnityTest] public IEnumerator LineNumbers_PastedMagoWithoutEnterNumbersEveryVisualLine()
        {
            const string source = "public class Mago {    private int vida;    private int dano;    private int alcance;    private int iniciativa;    private int velocidadeAtaque;    public Mago(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) {        this.vida = vida;        this.dano = dano;        this.alcance = alcance;        this.iniciativa = iniciativa;        this.velocidadeAtaque = velocidadeAtaque;    } } Mago mago = new Mago(5, 5, 5, 5, 5);";
            Load("paste", source); yield return null; yield return null;
            int count = input.textComponent.textInfo.lineCount;
            Assert.That(count, Is.GreaterThan(1));
            TMP_Text[] numbers = LineNumbers();
            Assert.That(numbers.Select(t => t.text), Is.EqualTo(
                Enumerable.Range(1, count).Select(n => n.ToString())));
            for (int i = 0; i < count; i++) AssertNumberBaseline(numbers[i], i);
            Assert.That(input.text, Is.EqualTo(source));
        }

        [UnityTest] public IEnumerator LineNumbers_GutterSitsCloserToLeftEdge()
        {
            Load("gutter", "public class Mago {}"); yield return null; yield return null;
            var gutter = input.transform.Find("CodeLineNumbers").GetComponent<RectTransform>();
            Assert.That(gutter.offsetMin.x, Is.InRange(0f, 2f));
        }

        [UnityTest] public IEnumerator LineNumbers_LongUnbrokenDocumentFitsVisualRowDigitsAfterScroll()
        {
            string source = string.Join(" ", Enumerable.Repeat("palavra", 3000));
            Load("long-wrap", source); yield return null; yield return null;
            int count = input.textComponent.textInfo.lineCount;
            Assert.That(count, Is.GreaterThan(99));
            input.verticalScrollbar.value = 1; yield return null; yield return null;
            TMP_Text[] numbers = LineNumbers();
            Assert.That(numbers.Last().text, Is.EqualTo(count.ToString()));
            foreach (TMP_Text number in numbers)
            {
                AssertNumberBaseline(number, int.Parse(number.text) - 1);
                Assert.That(number.preferredWidth, Is.LessThanOrEqualTo(number.rectTransform.rect.width + .5f));
            }
            Assert.That(input.textComponent.textInfo.lineCount, Is.EqualTo(count), "O layout deve estabilizar.");
            Assert.That(input.text, Is.EqualTo(source));
        }

        [UnityTest] public IEnumerator LineNumbers_FollowScrollAndOnlyCreateVisibleLabels()
        {
            Load("long", string.Join("\n", Enumerable.Repeat("// linha", 1000)));
            yield return null; yield return null;
            input.verticalScrollbar.value = 1;
            yield return null; yield return null;
            TMP_Text[] numbers = LineNumbers();
            Assert.That(numbers.Select(t => t.text), Does.Contain("1000"));
            Assert.That(int.Parse(numbers[0].text), Is.GreaterThan(1));
            Assert.That(input.transform.Find("CodeLineNumbers").GetComponentsInChildren<TMP_Text>(true).Length,
                Is.LessThan(40), "Documentos grandes devem reutilizar apenas os rótulos visíveis.");
            foreach (TMP_Text number in numbers)
            {
                AssertNumberBaseline(number, int.Parse(number.text) - 1);
                Assert.That(number.preferredWidth, Is.LessThanOrEqualTo(number.rectTransform.rect.width + .5f));
            }
            var codeCorners = new Vector3[4]; var gutterCorners = new Vector3[4];
            input.textViewport.GetWorldCorners(codeCorners);
            input.transform.Find("CodeLineNumbers").GetComponent<RectTransform>().GetWorldCorners(gutterCorners);
            Assert.That(gutterCorners[2].x, Is.LessThanOrEqualTo(codeCorners[0].x));
            Assert.That(gutterCorners[0].y, Is.EqualTo(codeCorners[0].y).Within(.5f));
            Assert.That(gutterCorners[1].y, Is.EqualTo(codeCorners[1].y).Within(.5f));
        }

        [UnityTest] public IEnumerator LineNumbers_RefreshAfterSwitchUndoAndSilentTextReplacement()
        {
            Load("mago", "a\nb\nc"); yield return null; yield return null;
            Load("ajustes", "mago.setVida(5);"); yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1" }));
            input.text += "\n"; yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1", "2" }));
            Assert.That(Undo(), Is.True); yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1" }));
            Load("mago", "a\nb\nc"); yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1", "2", "3" }));
            input.SetTextWithoutNotify("água\r\n\r\nfim\r\n");
            yield return null; yield return null;
            Assert.That(LineNumbers().Select(t => t.text), Is.EqualTo(new[] { "1", "2", "3", "4" }));
        }

        [UnityTest] public IEnumerator LineNumbers_GrowingDocumentDuringRenderKeepsNumberMaterials()
        {
            Load("small", "a"); yield return null; yield return null;
            bool loaded = false;
            Action<TMP_TextInfo> grow = null;
            grow = info =>
            {
                input.textComponent.OnPreRenderText -= grow;
                loaded = true;
                game.SourceCode = string.Join("\n", Enumerable.Repeat("// nova linha", 40));
            };
            input.textComponent.OnPreRenderText += grow;
            input.textComponent.SetVerticesDirty();
            yield return null; yield return null; yield return null;
            Assert.That(loaded, Is.True);
            foreach (TMP_Text label in LineNumbers())
                Assert.That(label.canvasRenderer.materialCount, Is.GreaterThan(0),
                    "O número " + label.text + " deve manter seu material após criar rótulos durante a renderização.");
        }

        [UnityTest] public IEnumerator LineNumbers_VisibleGlyphsSurviveViewportResize()
        {
#if UNITY_EDITOR
            var editorAssembly = typeof(UnityEditor.Editor).Assembly;
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var sizesType = editorAssembly.GetType("UnityEditor.GameViewSizes");
            var sizes = sizesType.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
            var group = sizesType.GetProperty("currentGroup", flags).GetValue(sizes);
            var viewType = editorAssembly.GetType("UnityEditor.GameView");
            var view = UnityEditor.EditorWindow.GetWindow(viewType);
            var selectedSize = viewType.GetProperty("selectedSizeIndex", flags);
            int previous = (int)selectedSize.GetValue(view);
            int first = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null);
            foreach (int width in new[] { 1920, 1280 })
            {
                var size = Activator.CreateInstance(editorAssembly.GetType("UnityEditor.GameViewSize"), new object[] {
                    Enum.Parse(editorAssembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"),
                    width, width == 1920 ? 1080 : 720, "TCC50 LineNumber Test" });
                group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size });
            }
            try
            {
                selectedSize.SetValue(view, first);
                yield return null; yield return null;
#endif
            Load("resize", string.Join("\n", Enumerable.Repeat("// linha", 40)));
            yield return null; yield return null;
#if UNITY_EDITOR
            selectedSize.SetValue(view, first + 1);
            yield return null; yield return null;
#endif
            Vector2 original = input.textViewport.offsetMin;
            input.textViewport.offsetMin = original + new Vector2(0, 200);
            yield return null; yield return null;
            input.textViewport.offsetMin = original;
            yield return null; yield return null;
            input.verticalScrollbar.value = 1;
            yield return null; yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D screen = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                Canvas canvas = input.GetComponentInParent<Canvas>();
                Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                var corners = new Vector3[4];
                input.transform.Find("CodeLineNumbers").GetComponent<RectTransform>().GetWorldCorners(corners);
                float bottom = RectTransformUtility.WorldToScreenPoint(camera, corners[0]).y;
                float top = RectTransformUtility.WorldToScreenPoint(camera, corners[1]).y;
                int checkedNumbers = 0;
                foreach (TMP_Text label in LineNumbers())
                {
                    TMP_CharacterInfo glyph = label.textInfo.characterInfo[0];
                    Vector2 min = RectTransformUtility.WorldToScreenPoint(camera, label.transform.TransformPoint(glyph.bottomLeft));
                    Vector2 max = RectTransformUtility.WorldToScreenPoint(camera, label.transform.TransformPoint(glyph.topRight));
                    if (min.y < bottom + 2 || max.y > top - 2) continue;
                    int x = Mathf.Clamp(Mathf.FloorToInt(min.x), 0, screen.width - 1);
                    int y = Mathf.Clamp(Mathf.FloorToInt(min.y), 0, screen.height - 1);
                    int width = Mathf.Clamp(Mathf.CeilToInt(max.x) - x, 1, screen.width - x);
                    int height = Mathf.Clamp(Mathf.CeilToInt(max.y) - y, 1, screen.height - y);
                    Color background = screen.GetPixel(Mathf.Clamp(x - 3, 0, screen.width - 1), y + height / 2);
                    Assert.That(screen.GetPixels(x, y, width, height).Any(c =>
                        c.r < background.r - .15f && c.g < background.g - .15f), Is.True,
                        "O número " + label.text + " precisa aparecer na imagem, não apenas na geometria.");
                    checkedNumbers++;
                }
                Assert.That(checkedNumbers, Is.GreaterThan(3));
            }
            finally { Object.Destroy(screen); }
#if UNITY_EDITOR
            }
            finally
            {
                selectedSize.SetValue(view, previous);
                group.GetType().GetMethod("RemoveCustomSize").Invoke(group, new object[] { first + 1 });
                group.GetType().GetMethod("RemoveCustomSize").Invoke(group, new object[] { first });
                view.Repaint();
            }
#endif
        }

        [UnityTest] public IEnumerator UndoRestoresPasteAndKeepsDocumentHistoriesIndependent()
        {
            Load("mago", "class Mago {}"); input.stringPosition = 6; input.selectionStringFocusPosition = 10;
            yield return null;
            input.text = "class Bruxo {}"; yield return null;
            Load("estrategia", "ação"); input.text = "ação\nágua"; yield return null;
            Assert.That(Undo(), Is.True); Assert.That(input.text, Is.EqualTo("ação"));
            Load("mago", "class Bruxo {}");
            Assert.That(Undo(), Is.True); Assert.That(input.text, Is.EqualTo("class Mago {}"));
            Assert.That(input.selectionStringAnchorPosition, Is.EqualTo(6)); Assert.That(input.selectionStringFocusPosition, Is.EqualTo(10));
            Assert.That(Undo(), Is.False);
        }
        [UnityTest] public IEnumerator ContinuousTypingUndoesAsOneEdit()
        {
            Load("mago", ""); input.text="a"; input.text="ab"; input.text="abc";
            yield return null;
            Assert.That(Undo(), Is.True); Assert.That(input.text, Is.Empty);
        }
        [UnityTest] public IEnumerator LongCodeUsesAnInternalScrollbarAndStableTextGeometry()
        {
            Load("mago", string.Join("\n", Enumerable.Repeat("// água e ação < >",100)));
            yield return null;
            Assert.That(input.verticalScrollbar, Is.Not.Null);
            Assert.That(input.verticalScrollbar.GetComponent<RectTransform>().rect.width, Is.InRange(4f,12f));
            Assert.That(input.textComponent.enableAutoSizing, Is.False);
            Assert.That(input.textComponent.richText, Is.False);
            Assert.That(input.textComponent.margin, Is.EqualTo(Vector4.zero));
            input.verticalScrollbar.value=1; yield return null;
            Assert.That(input.textComponent.rectTransform.anchoredPosition.y, Is.GreaterThan(0));
            Assert.That(input.interactable && !input.readOnly, Is.True);
        }
        [UnityTest] public IEnumerator SwitchingFromScrolledLongCodeToShortCodeKeepsTextAtTop()
        {
            Load("long", string.Join("\n", Enumerable.Repeat("// exemplo",60)));
            yield return null;
            input.verticalScrollbar.value=.8f;
            yield return null;
            Load("short", "mago.setAlcance(5);");
            yield return null; yield return null;
            Assert.That(input.textComponent.rectTransform.anchoredPosition.y,Is.EqualTo(0).Within(1f));
            Assert.That(input.verticalScrollbar.value,Is.EqualTo(0).Within(.01f));
        }
        [UnityTest] public IEnumerator NativeEditingAfterScrollAndAccentsKeepsCaretAligned()
        {
            string source=string.Join("\n",Enumerable.Repeat("// exemplo",50))+"\nágua <alvo>";
            Load("mago",source);
            input.caretBlinkRate=0; input.ActivateInputField();
            yield return null; yield return null;
            int position=source.IndexOf("água",StringComparison.Ordinal)+1;
            input.stringPosition=position; input.ForceLabelUpdate();
            input.ProcessEvent(new Event { type=EventType.KeyDown, keyCode=KeyCode.X, character='x' });
            yield return null; yield return null;
            Assert.That(input.text,Is.EqualTo(source.Insert(position,"x")));
            Assert.That(input.stringPosition,Is.EqualTo(position+1));
            var caret=input.GetComponentsInChildren<RectTransform>().First(t=>t.name.EndsWith("Caret",StringComparison.Ordinal));
            Assert.That(Vector2.Distance(caret.anchoredPosition,input.textComponent.rectTransform.anchoredPosition),Is.LessThan(.01f));
            var mesh=caret.GetComponent<CanvasRenderer>().GetMesh();
            Assert.That(mesh.vertexCount,Is.GreaterThanOrEqualTo(4));
            float expected=input.textComponent.textInfo.characterInfo[input.caretPosition].origin;
            Assert.That(mesh.vertices[0].x,Is.EqualTo(expected).Within(2f));
            Assert.That(Undo(),Is.True); yield return null;
            Assert.That(input.text,Is.EqualTo(source));
            Assert.That(input.isFocused,Is.True);
        }
        [UnityTest] public IEnumerator BothGrimoirePagesHaveThinInternalScrollbars()
        {
            SceneManager.LoadScene("GrimoireScene"); yield return null;
            var scrolls=Object.FindObjectsByType<ScrollRect>(FindObjectsSortMode.None);
            Assert.That(scrolls.Length, Is.EqualTo(2));
            foreach(var scroll in scrolls) {
                Assert.That(scroll.verticalScrollbar,Is.Not.Null);
                Assert.That(scroll.verticalScrollbar.GetComponent<RectTransform>().rect.width, Is.InRange(4f,12f));
            }
        }
        [Test] public void GameplayHoverHasHalfTheMenuGain()
        {
            var method=typeof(GameAudio).GetMethod("HoverGainForScene",BindingFlags.Static|BindingFlags.Public);
            Assert.That(method,Is.Not.Null);
            Assert.That(method.Invoke(null,new object[]{"MenuScene"}),Is.EqualTo(1f));
            Assert.That(method.Invoke(null,new object[]{"MainScene"}),Is.EqualTo(.5f));
            Assert.That(method.Invoke(null,new object[]{"GrimoireScene"}),Is.EqualTo(.5f));
        }
        private GameObject PrepareActors()
        {
            var constructor=typeof(MagoState).GetConstructors(Private).Single();
            game.ShowMago((MagoState)constructor.Invoke(new object[]{"mago",10,4,5,3,3,0}));
            game.ShowEnemies(new[]{new EnemyState("golem","Golem de Gelo",12,"gelo")});
            return GameObject.Find("EnemyMarker-golem");
        }
        [UnityTest] public IEnumerator EnemyFacesWizardAndWalksInsteadOfTeleporting()
        {
            var enemy=PrepareActors(); yield return null;
            Assert.That(enemy.GetComponent<SpriteRenderer>().flipX,Is.True);
            var method=typeof(GameplayBootstrapper).GetMethod("AnimateEnemyMove",Private);
            Assert.That(method,Is.Not.Null);
            float before=enemy.transform.position.x;
            method.Invoke(game,new object[]{enemy,14}); yield return new WaitForSecondsRealtime(.1f);
            Assert.That(enemy.transform.position.x,Is.LessThan(before));
            Assert.That(enemy.GetComponent<Animator>().GetBool("Walking"),Is.True);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.That(enemy.GetComponent<Animator>().GetBool("Walking"),Is.False);
        }
        [UnityTest] public IEnumerator WizardMovementUsesApprovedMapFootstep()
        {
            PrepareActors();
            typeof(GameplayBootstrapper).GetMethod("AnimateWizardMove",Private).Invoke(game,new object[]{1});
            yield return null;
            Assert.That(GameAudio.Instance.GetComponentsInChildren<AudioSource>().Any(s=>!s.loop && s.isPlaying && s.clip.name=="MapStep"),Is.True);
        }
        private Component HealthBar(int index)
        {
            var field=typeof(GameplayBootstrapper).GetField("actorHealthBars",Private);
            Assert.That(field,Is.Not.Null,"As barras precisam estar preparadas na cena.");
            var bars=(Array)field.GetValue(game);
            Assert.That(bars.Length,Is.EqualTo(CombatEngine.CellCount));
            var bar=bars.GetValue(index) as Component;
            Assert.That(bar,Is.Not.Null);
            return bar;
        }
        private T BarValue<T>(Component bar,string name) => (T)bar.GetType().GetProperty(name).GetValue(bar);

        [UnityTest] public IEnumerator HealthBars_FollowBothActorsAboveTheirHeadsWithReadableValues()
        {
            var enemy=PrepareActors(); yield return null;
            foreach(int index in new[]{0,1}) {
                var bar=HealthBar(index);
                Assert.That(bar.gameObject.activeInHierarchy,Is.True);
                var actor=BarValue<GameObject>(bar,"Target");
                Assert.That(actor,Is.Not.Null);
                Assert.That(bar.GetComponentInChildren<TMP_Text>().text,Is.EqualTo(index==0?"10/10":"12/12"));
                var rect=(RectTransform)bar.transform;
                var camera=(Camera)typeof(GameplayBootstrapper).GetField("arenaCamera",Private).GetValue(game);
                var head=actor.transform.Find("CombatHeadAnchor");
                float headY=head!=null?head.position.y:actor.GetComponent<SpriteRenderer>().bounds.max.y;
                Assert.That(WorldRect(rect).yMin,Is.GreaterThan(camera.WorldToScreenPoint(new Vector3(actor.transform.position.x,headY,0)).y));
                if(index==0) Assert.That(WorldRect(rect).yMax,Is.LessThan(WorldRect(GameObject.Find("MagoStatusCard").GetComponent<RectTransform>()).yMin),
                    "A barra do mago não pode encostar no cartão de atributos.");
                Vector2 position=rect.anchoredPosition;
                yield return new WaitForSecondsRealtime(.15f);
                Assert.That(Vector2.Distance(rect.anchoredPosition,position),Is.LessThan(1f),"Repouso não deve fazer a barra pular.");
                Assert.That(bar.GetComponentsInChildren<Graphic>(true).All(graphic=>!graphic.raycastTarget),Is.True);
            }
        }

        [UnityTest] public IEnumerator HealthBars_DamageWaitsForImpactAndLeavesAnimatedTrail()
        {
            PrepareActors(); yield return null;
            var bar=HealthBar(1);
            var constructor=typeof(CombatEvent).GetConstructors(Private).Single();
            var step=constructor.Invoke(new object[]{0,"Mago",CombatEventKind.Hit,"golem",CombatElement.Fire,4,15,-1});
            typeof(GameplayBootstrapper).GetMethod("LaunchCombatProjectile",Private).Invoke(game,new[]{step});
            yield return new WaitForSecondsRealtime(.2f);
            Assert.That(BarValue<int>(bar,"CurrentLife"),Is.EqualTo(12));
            float deadline=Time.unscaledTime+1;
            while(BarValue<int>(bar,"CurrentLife")==12 && Time.unscaledTime<deadline)yield return null;
            Assert.That(BarValue<int>(bar,"CurrentLife"),Is.EqualTo(8));
            Assert.That(BarValue<float>(bar,"TrailFraction"),Is.GreaterThan(BarValue<float>(bar,"FillFraction")));
            yield return new WaitForSecondsRealtime(.6f);
            Assert.That(BarValue<float>(bar,"TrailFraction"),Is.EqualTo(BarValue<float>(bar,"FillFraction")).Within(.001f));
            game.Reset(); yield return null;
            Assert.That(bar.gameObject.activeInHierarchy,Is.False);
            Assert.That(HealthBar(0).gameObject.activeInHierarchy,Is.False);
        }

        [UnityTest] public IEnumerator HealthBars_PauseFreezesTrailAndRetryRestoresLife()
        {
            PrepareActors(); yield return null;
            var engine=new CombatEngine(new CombatWizard(10,4,5,3,3,CombatElement.Neutral),
                new[]{new EnemyState("golem","Golem de Gelo",12,"gelo")});
            engine.Pause();
            typeof(GameplayBootstrapper).GetField("combat",Private).SetValue(game,engine);
            var bar=HealthBar(0);
            bar.GetType().GetMethod("SetHealth").Invoke(bar,new object[]{6,10,true});
            float trail=BarValue<float>(bar,"TrailFraction");
            yield return new WaitForSecondsRealtime(.4f);
            Assert.That(BarValue<float>(bar,"TrailFraction"),Is.EqualTo(trail));
            engine.Resume();
            yield return new WaitForSecondsRealtime(.6f);
            Assert.That(BarValue<float>(bar,"TrailFraction"),Is.EqualTo(.6f).Within(.001f));
            engine.ApplyDamage(10);
            typeof(GameplayBootstrapper).GetMethod("RetryCombat",Private).Invoke(game,null);
            yield return null;
            Assert.That(BarValue<int>(bar,"CurrentLife"),Is.EqualTo(10));
            Assert.That(BarValue<float>(bar,"FillFraction"),Is.EqualTo(1));
            Assert.That(BarValue<float>(bar,"TrailFraction"),Is.EqualTo(1));
        }

        private void Impact(GameObject actor, float direction)
        {
            var method=typeof(GameplayBootstrapper).GetMethod("PlayCombatImpact",Private);
            Assert.That(method,Is.Not.Null,"O acerto precisa de uma reação visual além do flash.");
            method.Invoke(game,new object[]{actor,direction});
        }

        [UnityTest] public IEnumerator AttackImpact_RecoilsBothSidesAndRestoresTheirPose()
        {
            var enemy=PrepareActors(); yield return null;
            var wizard=(GameObject)typeof(GameplayBootstrapper).GetField("wizardInstance",Private).GetValue(game);
            foreach(var actor in new[]{enemy,wizard}) {
                Vector3 position=actor.transform.position, scale=actor.transform.localScale;
                float direction=actor==wizard?-1:1;
                Impact(actor,direction);
                yield return new WaitForEndOfFrame();
                Assert.That((actor.transform.position.x-position.x)*direction,Is.GreaterThan(0));
                Assert.That(actor.transform.localScale.y,Is.LessThan(scale.y));
                Assert.That(actor.transform.localScale.x,Is.GreaterThan(scale.x));
                yield return new WaitForSecondsRealtime(.3f);
                Assert.That(Vector3.Distance(actor.transform.position,position),Is.LessThan(.001f));
                Assert.That(Vector3.Distance(actor.transform.localScale,scale),Is.LessThan(.001f));
            }
        }

        [UnityTest] public IEnumerator AttackImpact_RepeatedHitsAndClearDoNotAccumulateOffsets()
        {
            var enemy=PrepareActors(); yield return null;
            Vector3 position=enemy.transform.position, scale=enemy.transform.localScale;
            for(int i=0;i<4;i++) {
                Impact(enemy,1);
                yield return new WaitForEndOfFrame();
                Assert.That(enemy.transform.position.x-position.x,Is.LessThan(.2f));
            }
            typeof(GameplayBootstrapper).GetMethod("ClearCombatPresentation",Private).Invoke(game,null);
            Assert.That(Vector3.Distance(enemy.transform.position,position),Is.LessThan(.001f));
            Assert.That(enemy.transform.localScale,Is.EqualTo(scale));
        }

        [UnityTest] public IEnumerator AttackImpact_PauseFreezesReactionUntilResume()
        {
            var enemy=PrepareActors(); yield return null;
            var engine=new CombatEngine(new CombatWizard(10,4,5,3,3,CombatElement.Neutral),
                new[]{new EnemyState("golem","Golem de Gelo",12,"gelo")});
            engine.Pause();
            typeof(GameplayBootstrapper).GetField("combat",Private).SetValue(game,engine);
            Impact(enemy,1);
            yield return new WaitForEndOfFrame();
            Vector3 scale=enemy.transform.localScale, position=enemy.transform.position;
            yield return new WaitForSecondsRealtime(.3f);
            yield return new WaitForEndOfFrame();
            Assert.That(enemy.transform.localScale,Is.EqualTo(scale));
            Assert.That(Vector3.Distance(enemy.transform.position,position),Is.LessThan(.001f));
            engine.Resume();
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(enemy.transform.localScale.y,Is.GreaterThan(scale.y));
        }

        [UnityTest] public IEnumerator AttackImpact_OnlyEffectiveProjectileArrivalTriggersReaction()
        {
            PrepareActors(); yield return null;
            var wizard=(GameObject)typeof(GameplayBootstrapper).GetField("wizardInstance",Private).GetValue(game);
            var reactions=(System.Collections.IDictionary)typeof(GameplayBootstrapper).GetField("hitReactions",Private).GetValue(game);
            var launch=typeof(GameplayBootstrapper).GetMethod("LaunchCombatProjectile",Private);
            var constructor=typeof(CombatEvent).GetConstructors(Private).Single();
            foreach(var kind in new[]{CombatEventKind.Ineffective,CombatEventKind.Hit}) {
                var step=constructor.Invoke(new object[]{0,"golem",kind,"Mago",CombatElement.Neutral,4,0,-1});
                launch.Invoke(game,new[]{step});
                yield return new WaitForSecondsRealtime(.2f);
                Assert.That(reactions.Count,Is.Zero,"A reação não pode antecipar a chegada da magia.");
                float deadline=Time.unscaledTime+1;
                while(Time.unscaledTime<deadline && reactions.Count==0 &&
                    Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None).Length>0) yield return null;
                if(kind==CombatEventKind.Hit) {
                    Assert.That(reactions.Contains(wizard),Is.True,"O alvo deve reagir no momento do acerto.");
                } else Assert.That(reactions.Count,Is.Zero,"Magia ineficaz não representa dano recebido.");
                yield return new WaitForSecondsRealtime(.4f);
            }
        }

        [UnityTest] public IEnumerator WizardDamageIsRedEvenForNeutralDamage()
        {
            PrepareActors(); var wizard=(GameObject)typeof(GameplayBootstrapper).GetField("wizardInstance",Private).GetValue(game);
            typeof(GameplayBootstrapper).GetMethod("FlashCombatTarget",Private).Invoke(game,new object[]{wizard,CombatElement.Neutral});
            yield return null;
            var sprite=wizard.GetComponent<SpriteRenderer>();
            Assert.That(sprite.color.r,Is.GreaterThan(sprite.color.g));
            Assert.That(sprite.color.r,Is.GreaterThan(sprite.color.b));
            yield return new WaitForSecondsRealtime(.35f);
            Assert.That(sprite.color.g,Is.EqualTo(1f).Within(.01f));
        }
    }
}
