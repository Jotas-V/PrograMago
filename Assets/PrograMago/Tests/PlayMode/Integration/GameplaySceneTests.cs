using System.Collections;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using PrograMago.Domain;
using PrograMago.UnityIntegration;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace PrograMago.Tests.Integration
{
    public sealed class GameplaySceneTests
    {
        private TMP_InputField codeInput;
        private TMP_Text feedbackText;
        private Transform wizardSpawnPoint;
        private Camera arenaCamera;
        private Button battleButton;
        private GameplayBootstrapper bootstrapper;
        private TMP_Text battleProgressText;
        private TMP_Text titleText;
        private TMP_Text lessonText;
        private TMP_Text objectiveText;
        private TMP_Text hintText;
        private GameObject victoryOverlay;
        private Button nextBattleButton;
        private GameObject restartProgressPanel;
        private string progressSavePath;
        private byte[] previousProgressSave;

        private IEnumerator ContinueThroughMap()
        {
            var game = Object.FindFirstObjectByType<GameplayBootstrapper>();
            var field = typeof(GameplayBootstrapper).GetField("nextBattleButton",BindingFlags.NonPublic|BindingFlags.Instance);
            ((Button)field.GetValue(game)).onClick.Invoke();
            for (int i=0;i<120 && (game.LevelMap == null || !game.LevelMap.IsVisible);i++) yield return null;
            Assert.That(game.LevelMap, Is.Not.Null, "A próxima fase deve passar pelo mapa.");
            var flow = typeof(GameplayBootstrapper).GetField("learningFlowPresenter",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(game);
            var progress = (LearningProgress)flow.GetType().GetProperty("Progress").GetValue(flow);
            if (progress.Stage == LearningStage.JourneyCompleted) yield break;
            Assert.That(game.LevelMap.SelectPhase(progress.CurrentBattleIndex), Is.True);
            game.LevelMap.AdvanceTravel(30);
            for (int i=0;i<120 && game.IsMapActive;i++) yield return null;
            Assert.That(game.IsMapActive, Is.False);
        }

        [UnitySetUp]
        public IEnumerator LoadGameplayScene()
        {
            progressSavePath = Path.Combine(
                UnityEngine.Application.persistentDataPath, "programago-phase1.json");
            previousProgressSave = File.Exists(progressSavePath)
                ? File.ReadAllBytes(progressSavePath)
                : null;
            if (File.Exists(progressSavePath))
            {
                File.Delete(progressSavePath);
            }

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            bootstrapper = Object.FindFirstObjectByType<GameplayBootstrapper>();
            Assert.That(bootstrapper, Is.Not.Null);
            codeInput = FindSceneComponent<TMP_InputField>("CodeInput");
            feedbackText = FindSceneComponent<TMP_Text>("FeedbackText");
            wizardSpawnPoint = FindSceneObject("WizardSpawnPoint").transform;
            arenaCamera = FindSceneComponent<Camera>("Main Camera");
            battleButton = FindSceneComponent<Button>("BattleButton");
            battleProgressText = FindSceneComponent<TMP_Text>("BattleProgressText");
            titleText = FindSceneComponent<TMP_Text>("Title");
            lessonText = FindSceneComponent<TMP_Text>("LessonText");
            objectiveText = FindSceneComponent<TMP_Text>("ObjectiveText");
            hintText = FindSceneComponent<TMP_Text>("HintText");
            victoryOverlay = FindSceneObject("VictoryOverlay");
            nextBattleButton = FindSceneComponent<Button>("NextBattleButton");
            restartProgressPanel = FindSceneObject("RestartProgressPanel");

            Assert.That(wizardSpawnPoint.childCount, Is.Zero);
            Assert.That(FindSceneObjectOrNull("RuntimeFeedbackText"), Is.Null);
        }

        [UnityTearDown]
        public IEnumerator RestoreProgressSave()
        {
            GameplayBootstrapper liveBootstrapper =
                Object.FindFirstObjectByType<GameplayBootstrapper>();
            if (liveBootstrapper != null)
            {
                Object.Destroy(liveBootstrapper.gameObject);
                yield return null;
            }

            if (previousProgressSave == null)
            {
                if (File.Exists(progressSavePath))
                {
                    File.Delete(progressSavePath);
                }
            }
            else
            {
                File.WriteAllBytes(progressSavePath, previousProgressSave);
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator LearningFlow_LoadsFirstBattleContentAndKeepsOverlaysHidden()
        {
            Assert.That(battleProgressText.text, Does.Contain("Batalha 1/9"));
            Assert.That(FindSceneComponent<TMP_Text>("BattleButtonLabel").text, Is.EqualTo("Validar código"));
            Assert.That(titleText.text, Is.EqualTo("O nascimento do Mago"));
            Assert.That(lessonText.text, Does.Contain("O QUE É"));
            Assert.That(lessonText.gameObject.activeInHierarchy, Is.False);
            Assert.That(lessonText.text, Does.Contain("objeto"));
            Assert.That(lessonText.text, Does.Not.Contain("public class Mago"));
            Assert.That(FindSceneComponent<Button>("OpenGrimoireButton").gameObject.activeInHierarchy, Is.True);
            Assert.That(objectiveText.text, Does.Contain("TAREFA"));
            Assert.That(victoryOverlay.activeSelf, Is.False);
            Assert.That(restartProgressPanel.activeSelf, Is.False);

            yield return null;
        }

        [UnityTest]
        public IEnumerator WorkspaceToolbar_UsesBottomSelectorsWithoutMethodApproval()
        {
            Transform content = FindSceneObject("CodeTimeline").transform.Find("Viewport/Content");
            Assert.That(FindSceneComponent<TMP_Text>("CodeBlockButton1Label").text, Is.EqualTo("1 · Mago"));
            Assert.That(FindSceneComponent<TMP_Text>("CodeBlockButton2Label").text, Is.EqualTo("2 · Inimigo"));
            Assert.That(FindSceneComponent<TMP_Text>("CodeBlockButton3Label").text, Is.EqualTo("3 · Estratégia"));
            Assert.That(FindSceneObject("DefinitionBlocks").transform.parent, Is.SameAs(content));
            Assert.That(FindSceneObject("MethodsWorkspaceButton").transform.IsChildOf(content), Is.True);
            Assert.That(FindSceneObject("PreparationWorkspaceButton").transform.IsChildOf(content), Is.True);
            Assert.That(FindSceneObject("CombatActionPanel").transform.parent, Is.SameAs(content));
            Assert.That(FindSceneObject("DefinitionBlocks").transform.parent, Is.SameAs(content));

            Button approve = FindSceneComponent<Button>("ApproveMethodButton");
            Assert.That(approve.gameObject.activeSelf, Is.False);
            Assert.That(FindSceneObject("MethodsWorkspaceButton").activeSelf, Is.False);

            FindSceneComponent<Button>("PreparationWorkspaceButton").onClick.Invoke();
            yield return null;
            Assert.That(approve.gameObject.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator CombatControls_ArePreparedWithoutChangingTheFirstPhase()
        {
            GameObject actionPanel = FindSceneObject("CombatActionPanel");
            Button pauseButton = FindSceneComponent<Button>("PauseCombatButton");
            GameObject defeatOverlay = FindSceneObject("CombatDefeatOverlay");

            Assert.That(actionPanel.activeSelf, Is.False);
            Assert.That(pauseButton.gameObject.activeSelf, Is.False);
            Assert.That(defeatOverlay.activeSelf, Is.False);
            Assert.That(codeInput.interactable, Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CombatControls_AttackUpdatesVisibleLifeAndBlocksCodeEditing()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro")
            });
            bootstrapper.StartCombat();
            bootstrapper.AdvanceCombatTick();

            Assert.That(codeInput.interactable, Is.False);
            Assert.That(FindSceneObject("CombatActionPanel").activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("EnemyStatsText").text,
                Does.Contain("7/10"));
            Assert.That(FindSceneComponent<TMP_Text>("CombatStatusText").text,
                Does.Contain("3 de neutro"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CombatControls_ElementalWeaknessChangesDamageAndFeedbackColor()
        {
            object codeBlocks = typeof(GameplayBootstrapper).GetField(
                "codeBlocks", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            codeBlocks.GetType().GetMethod("Restore").Invoke(codeBlocks, new object[] { new[]
            {
                string.Empty, string.Empty,
                "if (alvo.getElemento().equals(\"gelo\")) { heroi.selecionarForma(\"piromante\"); } " +
                "else { heroi.selecionarForma(\"neutro\"); } heroi.lancarMagia(alvo);"
            }, 0 });
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("golem", "Golem de Gelo", 12, "gelo")
            });
            bootstrapper.StartCombat(CombatElement.Fire);
            bootstrapper.AdvanceCombatTick();

            Assert.That(FindSceneComponent<TMP_Text>("EnemyStatsText").text,
                Does.Contain("6/12"));
            TMP_Text status = FindSceneComponent<TMP_Text>("CombatStatusText");
            Assert.That(status.text, Does.Contain("6 de fogo"));
            Assert.That(status.color.r, Is.GreaterThan(status.color.b));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CombatControls_MagoMovesIntoRangeAndPauseDoesNotEnableReordering()
        {
            PrepareCombatMago(4, 3, 5, 5, 2);
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro")
            });
            bootstrapper.StartCombat();
            Vector3 before = wizardSpawnPoint.GetChild(0).position;
            FindSceneComponent<Button>("PauseCombatButton").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_Text>("CombatStatusText").text, Does.Contain("Pausado"));
            Assert.That(FindSceneComponent<TMP_Text>("CombatStatusText").text, Does.Not.Contain("arraste"));
            CombatActionDragHandle actionDrag = FindSceneObject("CombatAction1").GetComponent<CombatActionDragHandle>();
            Assert.That(actionDrag == null || !actionDrag.enabled, Is.True);
            FindSceneComponent<Button>("PauseCombatButton").onClick.Invoke();
            CombatEvent movement = bootstrapper.AdvanceCombatTick();
            Vector3 after = wizardSpawnPoint.GetChild(0).position;
            Assert.That(movement.Kind, Is.EqualTo(CombatEventKind.Move));
            Assert.That(after.x, Is.GreaterThan(before.x));
            Assert.That(FindSceneComponent<TMP_Text>("EnemyStatsText").text, Does.Contain("10/10"));
            Assert.That(FindSceneComponent<TMP_Text>("CombatStatusText").text,
                Does.Contain("avança"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator DefeatModal_CenteredCardBlocksBackgroundAndHasOnlyRetryAndMap()
        {
            PrepareCombatMago(1, 1, 1, 1, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("golem", "Golem de Gelo", 12, "gelo") });
            bootstrapper.StartCombat();
            for (int tick = 0; tick < 300 && !FindSceneObject("CombatDefeatOverlay").activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();
            yield return null; yield return null;
            var overlay = FindSceneObject("CombatDefeatOverlay").GetComponent<RectTransform>();
            var canvas = overlay.GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>();
            Assert.That(overlay.parent, Is.SameAs(canvas));
            Assert.That(overlay.rect.size, Is.EqualTo(canvas.rect.size));
            var image = overlay.GetComponent<Image>();
            Assert.That(image.raycastTarget, Is.True);
            Assert.That(image.sprite, Is.Null);
            Assert.That(image.color.a, Is.InRange(.6f, .85f));
            var card = FindSceneObject("CombatDefeatCard").GetComponent<RectTransform>();
            Assert.That(card.parent, Is.SameAs(overlay));
            Assert.That(card.rect.width, Is.InRange(400, 600));
            Assert.That(FindSceneObjectOrNull("EditAfterDefeatButton"), Is.Null);
            Assert.That(card.GetComponentsInChildren<Button>().Select(b => b.name),
                Is.EquivalentTo(new[] { "RetryCombatButton", "DefeatMapButton" }));
            var title = FindSceneComponent<TMP_Text>("CombatDefeatTitle");
            var body = FindSceneComponent<TMP_Text>("CombatDefeatBody");
            Assert.That(title.fontSize, Is.GreaterThanOrEqualTo(28));
            Assert.That(body.fontSize, Is.GreaterThanOrEqualTo(22));
            Assert.That(body.text, Does.Contain("código"));
            var previous = new Vector3[4]; var current = new Vector3[4];
            title.rectTransform.GetWorldCorners(previous);
            foreach (string name in new[] { "CombatDefeatBody", "RetryCombatButton", "DefeatMapButton" })
            {
                FindSceneObject(name).GetComponent<RectTransform>().GetWorldCorners(current);
                Assert.That(previous[0].y, Is.GreaterThan(current[1].y), name + " não deve sobrepor o item anterior.");
                System.Array.Copy(current, previous, 4);
            }
        }

        [UnityTest]
        public IEnumerator DefeatModal_ZeroLifeCannotEnableBattleOrStartAnotherCombat()
        {
            codeInput.text = "public class Mago {}";
            PrepareCombatMago(1, 1, 1, 1, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("golem", "Golem de Gelo", 12, "gelo") });
            bootstrapper.StartCombat();
            for (int tick = 0; tick < 300 && !FindSceneObject("CombatDefeatOverlay").activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();
            var field = typeof(GameplayBootstrapper).GetField("combat", BindingFlags.NonPublic | BindingFlags.Instance);
            var defeated = (CombatEngine)field.GetValue(bootstrapper);
            Assert.That(defeated.WizardLife, Is.Zero);
            bootstrapper.SetInteractionEnabled(true);
            Assert.That(battleButton.interactable, Is.False);
            Assert.That(codeInput.interactable, Is.False);
            bootstrapper.StartCombat(); battleButton.onClick.Invoke();
            Assert.That(field.GetValue(bootstrapper), Is.SameAs(defeated));
            Assert.That(defeated.WizardLife, Is.Zero);
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator CombatControls_DefeatOffersARestartWithFullLife()
        {
            PrepareCombatMago(1, 1, 1, 1, 1);
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("golem", "Golem de Gelo", 12, "gelo")
            });
            bootstrapper.StartCombat();
            FindSceneComponent<Button>("PauseCombatButton").onClick.Invoke();
            FindSceneComponent<Button>("PauseCombatButton").onClick.Invoke();
            for (int tick = 0; tick < 300 &&
                !FindSceneObject("CombatDefeatOverlay").activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();

            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.True);
            FindSceneComponent<Button>("RetryCombatButton").onClick.Invoke();
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.False);
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text,
                Does.Contain("Vida: 1/1"));
            Assert.That(FindSceneComponent<TMP_Text>("CombatAction1Label").text,
                Does.Contain("Atacar"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Timeline_HasFixedSelectorsAndOneNonDraggableAttackBlock()
        {
            codeInput.text = "public class Mago {}";
            PrepareCombatMago(4, 3, 15, 1, 2);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            GameObject source = FindSceneObject("CodeBlockButton1");
            GameObject target = FindSceneObject("CombatAction1");
            Transform content = FindSceneObject("CodeTimeline").transform.Find("Viewport/Content");
            Assert.That(source.transform.IsChildOf(content), Is.True);
            Assert.That(target.transform.IsChildOf(FindSceneObject("CombatActionPanel").transform), Is.True);
            CombatActionDragHandle sourceDrag = source.GetComponent<CombatActionDragHandle>();
            CombatActionDragHandle targetDrag = target.GetComponent<CombatActionDragHandle>();
            Assert.That(sourceDrag == null || !sourceDrag.enabled, Is.True);
            Assert.That(targetDrag == null || !targetDrag.enabled, Is.True);
            Assert.That(FindSceneObjectOrNull("CombatAction2"), Is.Null);
            Assert.That(FindSceneObject("AddCombatBlockButton").activeSelf, Is.False);
            Assert.That(FindSceneObject("RemoveCombatBlockButton").activeSelf, Is.False);
            FindSceneComponent<Button>("CombatAction1").onClick.Invoke();
            Assert.That(codeInput.text, Does.Contain("lancarMagia();"));
            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            Assert.That(FindSceneComponent<TMP_Text>("CodeBlockButton1Label").text, Does.StartWith("1"));
            FindSceneComponent<Button>("CodeBlockButton1").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text, Is.EqualTo("public class Mago {}"));
        }

        [UnityTest]
        public IEnumerator Arena_ShowsSixteenCellsAndCharactersStandOnTheSameGround()
        {
            PrepareCombatMago(4, 3, 15, 1, 2);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            bootstrapper.ToggleCombatPause();
            yield return null;
            Assert.That(FindSceneObject("ArenaCells").transform.childCount, Is.EqualTo(16));
            SpriteRenderer wizard = wizardSpawnPoint.GetChild(0).GetComponentInChildren<SpriteRenderer>();
            SpriteRenderer dummy = FindSceneComponent<SpriteRenderer>("EnemyMarker-boneco");
            Transform feet = wizardSpawnPoint.GetChild(0).Find("CombatFootAnchor");
            Assert.That(feet, Is.Not.Null);
            Assert.That(feet.position.y, Is.EqualTo(dummy.bounds.min.y).Within(0.02f));
            Assert.That(arenaCamera.WorldToViewportPoint(wizard.bounds.center).x, Is.LessThan(0.08f));
            Assert.That(arenaCamera.WorldToViewportPoint(dummy.bounds.center).x, Is.GreaterThan(0.92f));
        }
        [UnityTest]
        public IEnumerator EditorSelection_ButtonColorTracksOpenDocumentAfterInputGetsFocus()
        {
            var wizard = FindSceneComponent<Button>("CodeBlockButton1");
            var enemy = FindSceneComponent<Button>("CodeBlockButton2");
            var strategy = FindSceneComponent<Button>("CodeBlockButton3");
            foreach (var selected in new[] { wizard, enemy, strategy })
            {
                selected.onClick.Invoke();
                EventSystem.current.SetSelectedGameObject(codeInput.gameObject);
                yield return null;
                foreach (var other in new[] { wizard, enemy, strategy })
                    if (other != selected)
                        Assert.That(selected.colors.normalColor, Is.Not.EqualTo(other.colors.normalColor),
                            "O destaque deve indicar o documento aberto, sem depender do foco do botão.");
            }
        }

        [UnityTest]
        public IEnumerator EditorNavigation_LongToShortDocumentKeepsTextVisibleAndPersistentButtonColor()
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var document = typeof(GameplayBootstrapper)
                .GetField("codeBlocks", flags).GetValue(bootstrapper);
            string longCode = string.Join("\n", new string[120]).Replace("\n", "public class Mago {}\n");
            const string enemyCode = "public class Inimigo {}";
            document.GetType().GetMethod("Restore").Invoke(document, new object[] { new[] { longCode, enemyCode, "Mago ativo = mago;" }, 0 });
            codeInput.SetTextWithoutNotify(longCode);
            codeInput.stringPosition = 0;
            codeInput.textComponent.rectTransform.anchoredPosition = new Vector2(0, 1002);
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            yield return null;
            Assert.That(codeInput.text, Is.EqualTo(enemyCode));
            Assert.That(codeInput.textComponent.rectTransform.anchoredPosition.y, Is.EqualTo(0).Within(1));
            Assert.That(codeInput.textComponent.canvasRenderer.cull, Is.False, "O código não pode ficar fora da máscara.");
            var enemyButton = FindSceneComponent<Button>("CodeBlockButton2");
            var wizardButton = FindSceneComponent<Button>("CodeBlockButton1");
            Assert.That(enemyButton.colors.normalColor, Is.Not.EqualTo(wizardButton.colors.normalColor));
            EventSystem.current.SetSelectedGameObject(codeInput.gameObject);
            yield return null;
            Assert.That(enemyButton.colors.normalColor, Is.Not.EqualTo(wizardButton.colors.normalColor),
                "O destaque deve persistir enquanto o jogador edita o bloco.");
            FindSceneComponent<Button>("CodeBlockButton1").onClick.Invoke();
            yield return null;
            Assert.That(((string[])document.GetType().GetMethod("Snapshot").Invoke(document, null))[1], Is.EqualTo(enemyCode));
            Assert.That(wizardButton.colors.normalColor, Is.Not.EqualTo(enemyButton.colors.normalColor));
        }

        [UnityTest]
        public IEnumerator PolymorphicFinalStage_SubmitsStrategyRunsCombatAndReloadsVictory()
        {
            PrepareFinalBalanceLesson();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            object flow = typeof(GameplayBootstrapper).GetField("learningFlowPresenter", flags).GetValue(bootstrapper);
            var progress = (LearningProgress)flow.GetType().GetProperty("Progress").GetValue(flow);
            string strategy = codeInput.text;
            codeInput.textComponent.rectTransform.anchoredPosition = new Vector2(0, 1002);
            codeInput.text = strategy.Replace("else { ativo = mago; }", "");
            battleButton.onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo(strategy.Replace("else { ativo = mago; }", "")));
            Assert.That(codeInput.textComponent.rectTransform.anchoredPosition.y, Is.EqualTo(0).Within(1),
                "Batalhar não deve deixar o código fora da área visível.");
            Assert.That(progress.Stage, Is.EqualTo(LearningStage.Editing));
            Assert.That(progress.CurrentHint, Is.Not.Null, "Uma estratégia inválida deve mostrar uma dica da fase final.");
            Assert.That(progress.GetAttemptCount(progress.CurrentBattle.Id), Is.EqualTo(1));
            codeInput.text = strategy;
            battleButton.onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo(strategy), "O bloco aberto deve permanecer visível ao iniciar o combate.");
            Assert.That(progress.Stage, Is.EqualTo(LearningStage.BattleInProgress), feedbackText.text);
            Assert.That(bootstrapper.CurrentEnemies.Count, Is.EqualTo(4));
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat", flags).GetValue(bootstrapper);
            Assert.That(engine, Is.Not.Null, feedbackText.text);
            for (int tick = 0; tick < 300 && engine.Outcome == CombatOutcome.InProgress; tick++) engine.Tick();
            Assert.That(engine.Outcome, Is.EqualTo(CombatOutcome.Victory));
            Assert.That(bootstrapper.ReportBattleVictory(), Is.True);
            yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.True);
            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            var restored = Object.FindFirstObjectByType<GameplayBootstrapper>();
            Assert.That(restored.SourceCode, Does.Contain("Mago ativo"));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("BattleProgressText").text, Does.Contain("9/9"));
            yield return ContinueThroughMap();
            object restoredFlow = typeof(GameplayBootstrapper).GetField("learningFlowPresenter", flags).GetValue(restored);
            var restoredProgress = (LearningProgress)restoredFlow.GetType().GetProperty("Progress").GetValue(restoredFlow);
            Assert.That(restoredProgress.Stage, Is.EqualTo(LearningStage.JourneyCompleted));
        }

        private void PrepareFinalBalanceLesson(string build = "10,4,9,1,1")
        {
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            object flow = typeof(GameplayBootstrapper).GetField("learningFlowPresenter", flags).GetValue(bootstrapper);
            var progress = (LearningProgress)flow.GetType().GetProperty("Progress").GetValue(flow);
            for (int index = 0; index < 8; index++)
            {
                progress.RegisterSubmission();
                Assert.That(progress.TryStartBattle(progress.CurrentBattle.Criterion), Is.True);
                progress.ReportVictory();
                Assert.That(progress.ContinueAfterVictory(), Is.True, "A fase 9 deve estar liberada após a oitava.");
            }
            bootstrapper.ShowBattle(progress.CurrentBattle, 9, 9);
            Assert.That(codeInput.interactable, Is.True);
            string wizard = "public class Mago { private int vida; private int dano; private int alcance; private int iniciativa; private int velocidadeAtaque; " +
                "public Mago(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) { this.vida = vida; this.dano = dano; this.alcance = alcance; this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque; } " +
                "public void lancarMagia(Inimigo alvo) {} } Mago mago = new Mago(10,4,9,1,1);";
            foreach (string name in new[] { "Piromante", "Hidromante", "Eletromante" })
                wizard += "public class " + name + " extends Mago { public " + name +
                    "(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) { super(vida,dano,alcance,iniciativa,velocidadeAtaque); } " +
                    "@Override public void lancarMagia(Inimigo alvo) { super.lancarMagia(alvo); } }";
            string enemy = "public class Inimigo { private String nome; private int vida; private String elemento; " +
                "public Inimigo(String nome, int vida, String elemento) { this.nome = nome; this.vida = vida; this.elemento = elemento; } public String getElemento() { return elemento; } } " +
                "Inimigo boneco = new Inimigo(\"Boneco de Treinamento\",10,\"neutro\"); " +
                "Inimigo golem = new Inimigo(\"Golem de Gelo\",12,\"gelo\"); " +
                "Inimigo elemental = new Inimigo(\"Elemental de Fogo\",12,\"fogo\"); " +
                "Inimigo slime = new Inimigo(\"Slime Aquático\",12,\"água\");";
            string strategy = "Mago ativo = mago; if (alvo.getElemento().equals(\"gelo\")) { ativo = new Piromante(10,4,9,1,1); } " +
                "else if (alvo.getElemento().equals(\"fogo\")) { ativo = new Hidromante(10,4,9,1,1); } " +
                "else if (alvo.getElemento().equals(\"água\")) { ativo = new Eletromante(10,4,9,1,1); } else { ativo = mago; } ativo.lancarMagia(alvo);";
            var select = typeof(GameplayBootstrapper).GetMethod("SelectCodeBlock", flags);
            select.Invoke(bootstrapper, new object[] { 0 }); codeInput.text = wizard.Replace("10,4,9,1,1", build);
            select.Invoke(bootstrapper, new object[] { 1 }); codeInput.text = enemy;
            select.Invoke(bootstrapper, new object[] { 2 }); codeInput.text = strategy.Replace("10,4,9,1,1", build);
            Assert.That(bootstrapper.SourceCode, Does.Contain("Mago ativo"));
            Assert.That((bool)typeof(GameplayBootstrapper).GetMethod("CompileTimeline", flags).Invoke(bootstrapper, null), Is.True);
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_CombatDefeatRetryRestoresLifeAndPreservesEveryBlock()
        {
            PrepareFinalBalanceLesson();
            battleButton.onClick.Invoke();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat", flags).GetValue(bootstrapper);
            Assert.That(engine, Is.Not.Null, feedbackText.text);
            string source = bootstrapper.SourceCode;
            string active = codeInput.text;
            engine.ApplyDamage(engine.WizardLife);
            bootstrapper.AdvanceCombatTick();
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.True);
            FindSceneComponent<Button>("RetryCombatButton").onClick.Invoke();
            Assert.That(engine.WizardLife, Is.EqualTo(10));
            Assert.That(typeof(GameplayBootstrapper).GetField("attemptLife", flags).GetValue(bootstrapper), Is.EqualTo(10));
            Assert.That(engine.WizardPosition, Is.Zero);
            Assert.That(engine.CurrentTick, Is.Zero);
            Assert.That(engine.Enemies.All(enemy => enemy.Life == enemy.Source.Vida), Is.True);
            Assert.That(bootstrapper.SourceCode, Is.EqualTo(source));
            Assert.That(codeInput.text, Is.EqualTo(active));
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.False);
            Assert.That(battleButton.interactable, Is.False);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_InvalidSubmissionsAccumulateDamageAndRetryRestoresLife()
        {
            PrepareFinalBalanceLesson();
            var healthBars=(ActorHealthBar[])typeof(GameplayBootstrapper).GetField("actorHealthBars",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            string original = codeInput.text;
            codeInput.text = original.Replace("else { ativo = mago; }", "");
            string invalid = codeInput.text;
            for (int attempt = 1; attempt <= 5; attempt++)
            {
                battleButton.onClick.Invoke();
                Assert.That(codeInput.text, Is.EqualTo(invalid));
                Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text,
                    Does.Contain("Vida: " + (10 - attempt * 2) + "/10"));
                Assert.That(feedbackText.text, Does.Contain("2").And.Contain("vida"));
                Assert.That(healthBars[0].CurrentLife,Is.EqualTo(10-attempt*2));
            }
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.True);
            FindSceneComponent<Button>("RetryCombatButton").onClick.Invoke();
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.False);
            Assert.That(codeInput.text, Is.EqualTo(invalid));
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text, Does.Contain("Vida: 10/10"));
            Assert.That(healthBars[0].CurrentLife,Is.EqualTo(10),"A barra também precisa recuperar a vida ao tentar novamente.");
            codeInput.text = original;
            battleButton.onClick.Invoke();
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            Assert.That(engine.WizardLife, Is.EqualTo(10));
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_PenaltyRoundsUpForElevenLife()
        {
            PrepareFinalBalanceLesson("11,4,8,1,1");
            codeInput.text = codeInput.text.Replace("else { ativo = mago; }", "");
            battleButton.onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text, Does.Contain("Vida: 8/11"));
            Assert.That(feedbackText.text, Does.Contain("perdeu 3 de vida"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_OneLifePenaltyCausesDefeatAndCannotBeResubmitted()
        {
            PrepareFinalBalanceLesson("1,6,15,2,1");
            codeInput.text = codeInput.text.Replace("else { ativo = mago; }", "");
            battleButton.onClick.Invoke();
            Assert.That(feedbackText.text, Does.Contain("perdeu 1 de vida"));
            Assert.That(FindSceneObject("CombatDefeatOverlay").activeSelf, Is.True);
            string feedback = feedbackText.text;
            battleButton.onClick.Invoke();
            Assert.That(feedbackText.text, Is.EqualTo(feedback));
            bootstrapper.SetInteractionEnabled(true);
            Assert.That(battleButton.interactable, Is.False);
            Assert.That(codeInput.interactable, Is.False);
            bootstrapper.StartCombat();
            Assert.That(typeof(GameplayBootstrapper).GetField("combat", BindingFlags.NonPublic | BindingFlags.Instance)
                .GetValue(bootstrapper), Is.Null, "A morte por erros não pode iniciar combate com zero de vida.");
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_CorrectingCodeDoesNotHealSubmissionDamage()
        {
            PrepareFinalBalanceLesson();
            string original = codeInput.text;
            codeInput.text = original.Replace("else { ativo = mago; }", "");
            battleButton.onClick.Invoke();
            codeInput.text = original;
            battleButton.onClick.Invoke();
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            Assert.That(engine.WizardLife, Is.EqualTo(8));
            yield return null;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_ChangingBuildDoesNotHealSubmissionDamage()
        {
            PrepareFinalBalanceLesson();
            string original = codeInput.text;
            codeInput.text = original.Replace("else { ativo = mago; }", "");
            battleButton.onClick.Invoke();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var select = typeof(GameplayBootstrapper).GetMethod("SelectCodeBlock", flags);
            select.Invoke(bootstrapper, new object[] { 0 });
            codeInput.text = codeInput.text.Replace("10,4,9,1,1", "12,4,7,1,1");
            select.Invoke(bootstrapper, new object[] { 2 });
            codeInput.text = original.Replace("10,4,9,1,1", "12,4,7,1,1");
            battleButton.onClick.Invoke();
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat", flags).GetValue(bootstrapper);
            Assert.That(engine, Is.Not.Null, feedbackText.text);
            Assert.That(engine.WizardLife, Is.EqualTo(8));
            engine.Pause();
            yield return null;
            var bars=(ActorHealthBar[])typeof(GameplayBootstrapper).GetField("actorHealthBars",flags).GetValue(bootstrapper);
            Assert.That(bars[0].CurrentLife,Is.EqualTo(engine.WizardLife));
            Assert.That(bars[0].MaximumLife,Is.EqualTo(bootstrapper.CurrentMago.Vida),
                "O máximo da barra deve seguir o atributo vida da instância atual.");
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_DeadEnemyDisappearsWhileOtherEnemiesAreAlive()
        {
            PrepareFinalBalanceLesson();
            battleButton.onClick.Invoke();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat", flags).GetValue(bootstrapper);
            var markers = (List<GameObject>)typeof(GameplayBootstrapper).GetField("enemyMarkers", flags).GetValue(bootstrapper);
            for (int tick = 0; tick < 300 && engine.Enemies[3].Life > 0; tick++) bootstrapper.AdvanceCombatTick();
            Assert.That(engine.Enemies[3].Life, Is.Zero);
            Assert.That(engine.Enemies[2].Life, Is.GreaterThan(0));
            bootstrapper.enabled = false;
            yield return new WaitForSecondsRealtime(2f);
            var aliveAnimator = markers[2].GetComponent<Animator>();
            aliveAnimator.Play("Attack", 0, 0f);
            aliveAnimator.Update(0f);
            typeof(GameplayBootstrapper).GetMethod("PositionCombatActors", flags).Invoke(bootstrapper, null);
            Assert.That(markers[3].activeSelf, Is.False, "A animação de outro ator não pode manter o morto na tela.");
            Assert.That(markers[2].activeSelf, Is.True);
            bootstrapper.enabled = true;
        }

        [UnityTest]
        public IEnumerator FinalEncounterBalance_DefeatedSpritesRemainHiddenAfterVictory()
        {
            PrepareFinalBalanceLesson();
            battleButton.onClick.Invoke();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField("combat", flags).GetValue(bootstrapper);
            var markers = new List<GameObject>((List<GameObject>)typeof(GameplayBootstrapper).GetField("enemyMarkers", flags).GetValue(bootstrapper));
            for (int tick = 0; tick < 1000 && engine.Outcome == CombatOutcome.InProgress; tick++)
                bootstrapper.AdvanceCombatTick();
            Assert.That(engine.Outcome, Is.EqualTo(CombatOutcome.Victory));
            yield return new WaitForSecondsRealtime(9f);
            Assert.That(victoryOverlay.activeSelf, Is.True);
            foreach (var marker in markers) Assert.That(marker.activeSelf, Is.False, marker.name);
            yield return null;
            foreach (var marker in markers) Assert.That(marker.activeSelf, Is.False, "LateUpdate não deve ressuscitar " + marker.name);
        }
        [UnityTest]
        public IEnumerator MultiEnemyArena_FourVisualsAndFormChangesPreserveEnemyObjects()
        {
            PrepareCombatMago(5, 3, 15, 1, 1);
            var mago = bootstrapper.CurrentMago;
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro"),
                new EnemyState("golem", "Golem de Gelo", 12, "gelo"),
                new EnemyState("elemental", "Elemental de Fogo", 12, "fogo"),
                new EnemyState("slime", "Slime Aquático", 12, "água")
            });
            bootstrapper.StartCombat();
            bootstrapper.ToggleCombatPause();
            var engine = (CombatEngine)typeof(GameplayBootstrapper).GetField(
                "combat", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            var enemyStates = new List<CombatEnemy>(engine.Enemies);
            string[] variables = { "boneco", "golem", "elemental", "slime" };
            string[] controllers = { "Enemy-BonecoTreinamento", "Enemy-GolemGelo", "Enemy-ElementalFogo", "Enemy-SlimeAquatico" };
            var markers = new List<GameObject>();
            for (int index = 0; index < variables.Length; index++)
            {
                var marker = FindSceneObject("EnemyMarker-" + variables[index]);
                markers.Add(marker);
                var animator = marker.GetComponent<Animator>();
                Assert.That(animator, Is.Not.Null, variables[index] + " precisa da animação própria.");
                Assert.That(animator.runtimeAnimatorController.name, Is.EqualTo(controllers[index]));
                Assert.That(marker.GetComponent<SpriteRenderer>().color, Is.EqualTo(Color.white));
                Assert.That(engine.Enemies[index].Position, Is.EqualTo(15 - index));
            }
            var wizard = wizardSpawnPoint.GetChild(0).gameObject;
            var appearance = typeof(GameplayBootstrapper).GetMethod(
                "ApplyWizardAppearance", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (string form in new[] { "piromante", "hidromante", "eletromante", "neutro" })
            {
                appearance.Invoke(bootstrapper, new object[] { form });
                yield return null;
                Assert.That(wizardSpawnPoint.childCount, Is.EqualTo(1));
                Assert.That(wizardSpawnPoint.GetChild(0).gameObject, Is.SameAs(wizard));
                Assert.That(bootstrapper.CurrentMago, Is.SameAs(mago));
                for (int index = 0; index < variables.Length; index++)
                {
                    Assert.That(FindSceneObject("EnemyMarker-" + variables[index]), Is.SameAs(markers[index]));
                    Assert.That(engine.Enemies[index], Is.SameAs(enemyStates[index]));
                    Assert.That(engine.Enemies[index].Life, Is.EqualTo(index == 0 ? 10 : 12));
                    Assert.That(engine.Enemies[index].Position, Is.EqualTo(15 - index));
                }
            }
        }

        [UnityTest]
        public IEnumerator MultiEnemyArena_QueuedSpellsKeepTheirOwnWizardForm()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            var wizard = wizardSpawnPoint.GetChild(0).gameObject;
            var marker = FindSceneObject("EnemyMarker-boneco");
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var present = typeof(GameplayBootstrapper).GetMethod("PresentCombatStep", flags);
            present.Invoke(bootstrapper, new object[] { System.Activator.CreateInstance(typeof(CombatEvent), flags, null, new object[] { 0, "Mago", CombatEventKind.Hit, "boneco", CombatElement.Fire, 3, 0, -1 }, null) });
            present.Invoke(bootstrapper, new object[] { System.Activator.CreateInstance(typeof(CombatEvent), flags, null, new object[] { 1, "Mago", CombatEventKind.Hit, "boneco", CombatElement.Water, 3, 0, -1 }, null) });
            yield return new WaitForSecondsRealtime(0.1f);
            var animator = wizard.GetComponent<Animator>();
            Assert.That(animator.runtimeAnimatorController.name.ToLowerInvariant(), Does.Contain("piromante"));
            typeof(GameplayBootstrapper).GetMethod("RenderCombatState", flags).Invoke(bootstrapper, null);
            Assert.That(animator.runtimeAnimatorController.name.ToLowerInvariant(), Does.Contain("piromante"),
                "Atualizar o estado do motor não deve interromper a forma do lançamento em curso.");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(animator.runtimeAnimatorController.name.ToLowerInvariant(), Does.Contain("hidromante"));
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(GameObject.Find("FireProjectile(Clone)"), Is.Not.Null);
            Assert.That(GameObject.Find("WaterProjectile(Clone)"), Is.Not.Null);
            Assert.That(FindSceneObject("EnemyMarker-boneco"), Is.SameAs(marker));
            Assert.That(wizardSpawnPoint.childCount, Is.EqualTo(1));
            Assert.That(wizardSpawnPoint.GetChild(0).gameObject, Is.SameAs(wizard));
        }
        [UnityTest]
        public IEnumerator Arena_PreviewEnemyRemainsInLastCellAfterCameraResize()
        {
            PrepareCombatMago(4, 3, 15, 1, 2);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            yield return null;
            float originalSize = arenaCamera.orthographicSize;
            arenaCamera.orthographicSize *= 1.2f;
            yield return null;
            SpriteRenderer dummy = FindSceneComponent<SpriteRenderer>("EnemyMarker-boneco");
            float position = arenaCamera.WorldToViewportPoint(dummy.bounds.center).x;
            arenaCamera.orthographicSize = originalSize;
            Assert.That(position, Is.EqualTo(15.5f / 16).Within(0.005f));
        }
        [UnityTest]
        public IEnumerator Arena_BackdropFillsFrameEvenUnderScaledParent()
        {
            SpriteRenderer forest = FindSceneComponent<SpriteRenderer>("ForestBackdrop0");
            var scaledParent = new GameObject("ScaledBackdropParent");
            scaledParent.transform.localScale = Vector3.one * 0.5f;
            forest.transform.SetParent(scaledParent.transform, true);
            yield return null;
            float left = arenaCamera.WorldToViewportPoint(forest.bounds.min).x;
            float right = arenaCamera.WorldToViewportPoint(forest.bounds.max).x;
            Object.Destroy(scaledParent);
            Assert.That(left, Is.EqualTo(0).Within(0.005f));
            Assert.That(right, Is.EqualTo(0.5f).Within(0.005f));
        }
        [UnityTest]
        public IEnumerator Scene_ReusesAuthoredPresentationAndHidesEditorCharacters()
        {
            yield return null;
            var objects = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (string name in new[] { "ForestBackdrop0", "ForestBackdrop1", "CodeTimeline",
                "ArenaCells", "CodeBlockButton1", "CombatAction1", "EnemyGuidePanel" })
            {
                int count = 0;
                foreach (var root in objects)
                    foreach (var item in root.GetComponentsInChildren<Transform>(true))
                        if (item.name == name) count++;
                Assert.That(count, Is.EqualTo(1), name + " não pode ser recriado no Play.");
            }
            Assert.That(FindSceneObject("ArenaEditorPreview").activeSelf, Is.False);
            Assert.That(bootstrapper.CurrentMago, Is.Null);
            Assert.That(wizardSpawnPoint.childCount, Is.Zero);
        }
        [UnityTest]
        public IEnumerator HealthBars_UseTheLifeAttributeFromEachObjectInstance()
        {
            foreach(int life in new[]{3,5,11}) {
                PrepareCombatMago(life,1,1,1,1);
                yield return null;
                var bars=(ActorHealthBar[])typeof(GameplayBootstrapper).GetField("actorHealthBars",
                    BindingFlags.Instance|BindingFlags.NonPublic).GetValue(bootstrapper);
                Assert.That(bars[0].CurrentLife,Is.EqualTo(life));
                Assert.That(bars[0].MaximumLife,Is.EqualTo(life));
                Assert.That(bars[0].GetComponentInChildren<TMP_Text>().text,Is.EqualTo($"{life}/{life}"));
            }
        }

        private void PrepareCombatMago(int life, int damage, int range,
            int initiative, int attackSpeed)
        {
            var values = new Dictionary<string, int>
            {
                ["vida"] = life,
                ["dano"] = damage,
                ["alcance"] = range,
                ["iniciativa"] = initiative,
                ["velocidadeAtaque"] = attackSpeed
            };
            bootstrapper.ShowMago(MagoState.FromValidatedProgram(new ValidatedMagoProgram(
                "Mago", values.Keys, "heroi", values, 25)));
        }

        [UnityTest]
        public IEnumerator Timeline_RetryAfterDefeatPreservesCodeAndRestoresLifeWithoutEditExit()
        {
            PrepareCombatMago(1, 1, 1, 1, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("golem", "Golem de Gelo", 12, "gelo") });
            bootstrapper.StartCombat();
            for (int tick = 0; tick < 300 && !FindSceneObject("CombatDefeatOverlay").activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();
            string original = codeInput.text;
            Assert.That(FindSceneObjectOrNull("EditAfterDefeatButton"), Is.Null);
            FindSceneComponent<Button>("RetryCombatButton").onClick.Invoke();
            yield return null;
            Assert.That(FindSceneObject("CombatActionPanel").activeSelf, Is.True);
            Assert.That(codeInput.interactable, Is.False);
            Assert.That(codeInput.text, Is.EqualTo(original));
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text, Does.Contain("Vida: 1/1"));
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Is.Empty);
        }

        [UnityTest]
        public IEnumerator Timeline_LegacyActionsMigrateToOneAttackAndPreserveSourceCode()
        {
            bootstrapper.SourceCode = "public class Mago {}";
            PrepareCombatMago(1, 3, 15, 5, 1);
            var blocksField = typeof(GameplayBootstrapper).GetField(
                "combatCodeBlocks", BindingFlags.Instance | BindingFlags.NonPublic);
            var savedBlocks = (List<string>)blocksField.GetValue(bootstrapper);
            savedBlocks.Clear();
            savedBlocks.AddRange(new[] { "analisarAlvo();", "selecionarMagia();", "lancarMagia();" });
            typeof(GameplayBootstrapper).GetMethod(
                "RestoreTimelineOrder", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(bootstrapper, new object[] { new[] { 0, 1, 2, 3, 4, 5 } });
            Assert.That(bootstrapper.SourceCode, Is.EqualTo("public class Mago {}"));
            Assert.That(savedBlocks, Is.EqualTo(new[] { "lancarMagia();" }));
            typeof(GameplayBootstrapper).GetMethod(
                "SaveProgress", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(bootstrapper, null);
            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            PhaseOneSaveData saved = JsonUtility.FromJson<PhaseOneSaveData>(File.ReadAllText(progressSavePath));
            Assert.That(saved.combatBlocks, Is.EqualTo(new[] { "lancarMagia();" }));
            Assert.That(saved.timelineOrder, Is.EqualTo(new[] { 0, 1, 2, 3 }));
            Assert.That(FindSceneComponent<TMP_Text>("CombatAction1Label").text, Is.EqualTo("1 · Atacar"));
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text, Is.EqualTo("public class Mago {}"));
        }

        [UnityTest]
        public IEnumerator Timeline_StaysInFooterAndSelectingArrowShowsItsCode()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            RectTransform editor = FindSceneComponent<RectTransform>("CodeEditorPanel");
            float width = editor.anchorMax.x;
            bootstrapper.StartCombat();
            Assert.That(editor.anchorMax.x, Is.EqualTo(width));
            Transform content = FindSceneObject("CodeTimeline").transform.Find("Viewport/Content");
            Assert.That(FindSceneObject("CombatActionPanel").transform.parent, Is.SameAs(content));
            Assert.That(FindSceneObject("DefinitionBlocks").transform.parent, Is.SameAs(content));
            Assert.That(FindSceneObject("DefinitionBlocks").transform.parent, Is.SameAs(content));
            FindSceneComponent<Button>("CombatAction1").onClick.Invoke();
            Assert.That(codeInput.text, Does.Contain("lancarMagia();"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CombatCast_ReleaseFollowsPoseAndAttackFinishesWithinHalfSecond()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            bootstrapper.AdvanceCombatTick();
            var animator = wizardSpawnPoint.GetComponentInChildren<Animator>();
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Is.Empty,
                "O projétil deve aguardar a pose do cajado apontando para o alvo.");
            yield return new WaitForSecondsRealtime(0.38f);
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"), Is.True);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.GreaterThanOrEqualTo(0.64f));
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"), Is.False,
                "O ataque não deve continuar por 1,67 segundos.");
            Assert.That(animator.speed, Is.EqualTo(0.30f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator CombatCast_PauseFreezesWindupBeforeRelease()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            bootstrapper.AdvanceCombatTick();
            yield return new WaitForSecondsRealtime(0.1f);
            bootstrapper.ToggleCombatPause();
            yield return null;
            var animator = wizardSpawnPoint.GetComponentInChildren<Animator>();
            float pausedPose = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).normalizedTime, Is.EqualTo(pausedPose).Within(0.01f));
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Is.Empty);
            bootstrapper.ToggleCombatPause();
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator CombatCast_ConsecutiveAttacksEachReleaseAProjectile()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            bootstrapper.AdvanceCombatTick();
            for (int tick = 0; tick < 15; tick++) bootstrapper.AdvanceCombatTick();
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Is.Empty);
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            yield return new WaitForSecondsRealtime(0.53f);
            Assert.That(Object.FindObjectsByType<CombatProjectileView>(FindObjectsSortMode.None), Has.Length.EqualTo(2));
        }
        [UnityTest]
        public IEnumerator CombatProjectile_TravelsBetweenCharacterCentersUnderScale()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            var wizard = wizardSpawnPoint.GetComponentInChildren<SpriteRenderer>();
            var enemy = FindSceneComponent<SpriteRenderer>("EnemyMarker-boneco");
            wizard.transform.localScale *= 1.2f;
            enemy.transform.localScale *= 0.8f;
            bootstrapper.AdvanceCombatTick();
            CombatProjectileView projectile = null;
            float deadline = Time.realtimeSinceStartup + 1f;
            while (projectile == null && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                projectile = Object.FindFirstObjectByType<CombatProjectileView>();
            }
            Assert.That(projectile, Is.Not.Null);
            bootstrapper.ToggleCombatPause();
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            Vector3 origin = (Vector3)typeof(CombatProjectileView).GetField("origin", flags).GetValue(projectile);
            Vector3 destination = (Vector3)typeof(CombatProjectileView).GetField("destination", flags).GetValue(projectile);
            Assert.That(Vector3.Distance(origin, wizard.bounds.center), Is.LessThan(0.01f),
                "A magia deve sair do meio do sprite do Mago, respeitando sua escala.");
            Assert.That(Vector3.Distance(destination, enemy.bounds.center), Is.LessThan(0.01f),
                "O destino deve ser o meio do sprite do inimigo.");
            bootstrapper.ToggleCombatPause();
            yield return new WaitForSecondsRealtime(0.48f);
            Assert.That(projectile, Is.Not.Null);
            Assert.That(Vector3.Distance(projectile.transform.position, destination), Is.LessThan(0.01f));
        }
        [UnityTest]
        public IEnumerator CombatProjectile_HitProducesVisibleTravelAndPauseFreezesIt()
        {
            PrepareCombatMago(1, 3, 15, 5, 1);
            bootstrapper.ShowEnemies(new[] { new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro") });
            bootstrapper.StartCombat();
            bootstrapper.AdvanceCombatTick();
            yield return new WaitForSecondsRealtime(0.4f);
            GameObject projectile = GameObject.Find("NeutralProjectile(Clone)");
            Assert.That(projectile, Is.Not.Null);
            bootstrapper.ToggleCombatPause();
            Vector3 before = projectile.transform.position;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.That(projectile.transform.position, Is.EqualTo(before));
            bootstrapper.ToggleCombatPause();
            yield return new WaitForSecondsRealtime(0.15f);
            Assert.That(projectile.transform.position, Is.Not.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator CodeBlocks_SwitchingPreservesEachTextInTheVisibleEditor()
        {
            Button first = FindSceneComponent<Button>("CodeBlockButton1");
            Button second = FindSceneComponent<Button>("CodeBlockButton2");
            Button third = FindSceneComponent<Button>("CodeBlockButton3");
            Assert.That(third.interactable, Is.True);

            codeInput.text = "public class Mago {}";
            second.onClick.Invoke();
            yield return null;
            Assert.That(codeInput.text, Is.Empty);

            codeInput.text = "public class Inimigo {}";
            third.onClick.Invoke();
            yield return null;
            Assert.That(codeInput.text, Is.Empty);
            Assert.That(codeInput.interactable, Is.True);
            codeInput.text = "mago.lancarMagia(alvo);";
            second.onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo("public class Inimigo {}"));
            third.onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo("mago.lancarMagia(alvo);"));
            first.onClick.Invoke();
            yield return null;
            Assert.That(codeInput.text, Is.EqualTo("public class Mago {}"));
            second.onClick.Invoke();
            yield return null;
            Assert.That(codeInput.text, Is.EqualTo("public class Inimigo {}"));
        }

        [UnityTest]
        public IEnumerator CodeBlocks_ReloadRestoresTextsAndAllowsStrategySelection()
        {
            object codeBlocks = typeof(GameplayBootstrapper).GetField(
                "codeBlocks", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            codeBlocks.GetType().GetMethod("Restore").Invoke(codeBlocks, new object[] { new[]
            {
                "public class Mago {}", "public class Inimigo {}", "if (alvo) { mago.selecionarForma(\"neutro\"); }"
            }, 0 });
            codeInput.text = "public class Mago {}";
            typeof(GameplayBootstrapper).GetMethod(
                "SaveProgress", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(bootstrapper, null);

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo("public class Mago {}"));
            PhaseOneSaveData saved = JsonUtility.FromJson<PhaseOneSaveData>(
                File.ReadAllText(progressSavePath));
            Assert.That(saved.sourceBlocks[2],
                Is.EqualTo("if (alvo) { mago.selecionarForma(\"neutro\"); }"));
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo("public class Inimigo {}"));
            Assert.That(FindSceneComponent<Button>("CodeBlockButton3").interactable, Is.True);
            FindSceneComponent<Button>("CodeBlockButton3").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo(saved.sourceBlocks[2]));
        }

        [UnityTest]
        public IEnumerator CodeBlocks_BattleReadsCodeFromHiddenBlock()
        {
            codeInput.text = "public class Mago {}";
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            Assert.That(codeInput.text, Is.Empty);

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(victoryOverlay.activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Does.Contain("Classe Mago declarada"));
        }

        [UnityTest]
        public IEnumerator CodeBlocks_BattleErrorPointsToHiddenBlockAndLocalLine()
        {
            codeInput.text = "public class Mago {}";
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            codeInput.text = "\n#";
            FindSceneComponent<Button>("CodeBlockButton1").onClick.Invoke();

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(feedbackText.text, Does.Contain("Inimigo · linha 2:"));
            Assert.That(feedbackText.text, Does.Contain("'#'").And.Not.Contain("LEX001"));
            Assert.That(codeInput.text, Is.EqualTo("\n#"));
            Assert.That(victoryOverlay.activeSelf, Is.False);
            FindSceneComponent<Button>("CodeBlockButton1").onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo("public class Mago {}"));
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            Assert.That(codeInput.text, Is.EqualTo("\n#"));
        }

        [UnityTest]
        public IEnumerator CodeBlocks_LegacySingleTextSaveOpensInFirstBlock()
        {
            codeInput.text = "public class Mago {}";
            Object.DestroyImmediate(bootstrapper);
            PhaseOneSaveData legacy = JsonUtility.FromJson<PhaseOneSaveData>(
                File.ReadAllText(progressSavePath));
            legacy.version = 1;
            System.Array.Resize(ref legacy.battleIds, 3);
            System.Array.Resize(ref legacy.attemptCounts, 3);
            System.Array.Resize(ref legacy.failedCounts, 3);
            System.Array.Resize(ref legacy.completed, 3);
            legacy.sourceBlocks = null;
            legacy.activeBlock = 0;
            File.WriteAllText(progressSavePath, JsonUtility.ToJson(legacy));

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo("public class Mago {}"));
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Arena_ApprovedEnemiesAppearOnRightAndResetRemovesThem()
        {
            bootstrapper.ShowEnemies(new[]
            {
                new EnemyState("boneco", "Boneco de Treinamento", 10, "neutro"),
                new EnemyState("golem", "Golem de Gelo", 12, "gelo")
            });
            yield return null;

            GameObject marker = GameObject.Find("EnemyMarker-boneco");
            Assert.That(marker, Is.Not.Null);
            Assert.That(marker.GetComponent<SpriteRenderer>(), Is.Not.Null);
            Assert.That(Camera.main.WorldToViewportPoint(marker.transform.position).x,
                Is.GreaterThan(0.5f));
            Assert.That(FindSceneComponent<TMP_Text>("EnemyStatsText").text,
                Does.Contain("Boneco de Treinamento"));

            bootstrapper.Reset();
            yield return null;
            Assert.That(GameObject.Find("EnemyMarker-boneco"), Is.Null);
        }

        [UnityTest]
        public IEnumerator Battle_InvalidCode_RevealsProgressiveHint()
        {
            codeInput.text = "public class Bruxo {}";

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(feedbackText.text, Does.Contain("'Bruxo'").And.Contain("Use 'Mago'.").And.Not.Contain("CLASS001"));
            Assert.That(hintText.text, Does.StartWith("DICA"));
            Assert.That(hintText.text, Does.Contain("modelo"));
            Assert.That(codeInput.interactable, Is.True);
            Assert.That(battleButton.interactable, Is.True);
        }

        [UnityTest]
        public IEnumerator Battle_ValidCodeWithoutEnemy_ShowsVictoryReviewImmediately()
        {
            codeInput.text = "public class Mago {}";

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(codeInput.interactable, Is.False);
            Assert.That(battleButton.interactable, Is.False);
            Assert.That(victoryOverlay.activeSelf, Is.True);
            Assert.That(
                FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Is.EqualTo("Classe Mago declarada!"));
            Assert.That(FindSceneComponent<TMP_Text>("VictoryAchievementText").text, Is.Not.Empty);
            Assert.That(
                FindSceneComponent<TMP_Text>("VictoryReviewText").text,
                Does.Contain("classe").IgnoreCase);
            Assert.That(nextBattleButton.GetComponentInChildren<TMP_Text>().text, Is.EqualTo("Próxima fase"));
        }

        [UnityTest]
        public IEnumerator NextBattle_AfterVictory_AdvancesAndPreservesEditorCode()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;

            yield return ContinueThroughMap();

            Assert.That(battleProgressText.text, Does.Contain("Batalha 2/9"));
            Assert.That(titleText.text, Is.EqualTo("Estado protegido"));
            Assert.That(codeInput.text, Is.EqualTo("public class Mago {}"));
            Assert.That(codeInput.interactable, Is.True);
            Assert.That(battleButton.interactable, Is.True);
            Assert.That(victoryOverlay.activeSelf, Is.False);
        }

        [UnityTest]
        public IEnumerator AutomaticVictory_CannotBeOverriddenByDefeat()
        {
            const string submittedCode = "public class Mago {}";
            codeInput.text = submittedCode;
            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(bootstrapper.ReportBattleDefeat(), Is.False);
            yield return null;

            Assert.That(codeInput.text, Is.EqualTo(submittedCode));
            Assert.That(codeInput.interactable, Is.False);
            Assert.That(battleButton.interactable, Is.False);
            Assert.That(victoryOverlay.activeSelf, Is.True);
        }

        [UnityTest]
        public IEnumerator WizardSpawnPoint_TracksLeftSideOfArenaWhenAspectChanges()
        {
            AssertWizardViewportPosition(new Vector2(0.03125f, 0.79f));

            arenaCamera.aspect = 0.75f;
            yield return null;

            AssertWizardViewportPosition(new Vector2(0.03125f, 0.79f));
        }

        [UnityTest]
        public IEnumerator Editor_IsConfiguredForMultipleLines()
        {
            Assert.That(codeInput.lineType, Is.EqualTo(TMP_InputField.LineType.MultiLineNewline));
            Assert.That(codeInput.interactable, Is.True);
            Assert.That(codeInput.readOnly, Is.False);
            Assert.That(codeInput.text, Is.Empty);

            yield return null;
        }

        [UnityTest]
        public IEnumerator Editor_ReturnKey_InsertsNewLineAndKeepsEditing()
        {
            codeInput.ActivateInputField();
            codeInput.text = "public";
            codeInput.caretPosition = codeInput.text.Length;
            codeInput.ProcessEvent(Event.KeyboardEvent("return"));

            yield return null;

            Assert.That(codeInput.text, Is.EqualTo("public\n"));
            Assert.That(codeInput.isFocused, Is.True);
        }

        [UnityTest]
        public IEnumerator Edit_ValidDeclaration_ShowsPreviewWithoutFeedback()
        {
            codeInput.text = "public class Mago {}";

            yield return null;

            AssertWizardAtSpawn(active: true);
            Assert.That(feedbackText.text, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Edit_InvalidDeclaration_HidesPreviewWithoutFeedback()
        {
            codeInput.text = "public class Mago {}";
            yield return null;

            codeInput.text = "public class Bruxo {}";
            yield return null;

            AssertWizardAtSpawn(active: false);
            Assert.That(feedbackText.text, Is.Empty);
        }

        [UnityTest]
        public IEnumerator BattleButton_ValidatesCodeAndUsesBattleLabel()
        {
            GameObject battleObject = FindSceneObjectOrNull("BattleButton");
            Assert.That(battleObject, Is.Not.Null);
            var button = battleObject.GetComponent<Button>();
            var label = battleObject.GetComponentInChildren<TMP_Text>();
            Assert.That(button, Is.Not.Null);
            Assert.That(label, Is.Not.Null);
            Assert.That(label.text, Is.EqualTo("Validar código"));
            codeInput.text = "public class Mago {}";

            button.onClick.Invoke();
            yield return null;

            Assert.That(feedbackText.text, Is.EqualTo("Código validado!"));
            Assert.That(codeInput.text, Is.EqualTo("public class Mago {}"));
        }

        [UnityTest]
        public IEnumerator EditorActions_ExposeOnlyBattleButton()
        {
            Assert.That(FindSceneObjectOrNull("BattleButton"), Is.Not.Null);
            Assert.That(FindSceneObjectOrNull("SubmitButton"), Is.Null);
            Assert.That(FindSceneObjectOrNull("RestartButton"), Is.Null);

            yield return null;
        }

        [UnityTest]
        public IEnumerator Battle_ValidDeclaration_ShowsConfirmationAndMagoPrefabVisible()
        {
            codeInput.text = "public class Mago {}";

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(feedbackText.text, Is.EqualTo("Código validado!"));
            AssertWizardAtSpawn(active: true);
        }

        [UnityTest]
        public IEnumerator Battle_ValidatedInstance_ShowsMappedAttributesAndRemainingPoints()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            const string attributeCode =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; }";
            codeInput.text = attributeCode;
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();
            Assert.That(codeInput.text, Is.EqualTo(attributeCode));

            codeInput.text =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; " +
                "public Mago(int dano, int vida, int alcance, int iniciativa, int velocidadeAtaque) { " +
                "this.vida = vida; this.dano = dano; this.alcance = alcance; " +
                "this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque; } } " +
                "Mago heroi = new Mago(7, 5, 3, 4, 2);";
            battleButton.onClick.Invoke();
            yield return null;

            TMP_Text stats = FindSceneComponent<TMP_Text>("MagoStatsText");
            Assert.That(stats.text, Does.Contain("Vida: 5"));
            Assert.That(stats.text, Does.Contain("Dano: 7"));
            Assert.That(stats.text, Does.Contain("Alcance: 3"));
            Assert.That(stats.text, Does.Contain("Iniciativa: 4"));
            Assert.That(stats.text, Does.Contain("Velocidade: 2"));
            Assert.That(stats.text, Does.Contain("Pontos: 21/25"));
            Assert.That(wizardSpawnPoint.GetChild(0).GetComponent<SpriteRenderer>().color.a,
                Is.EqualTo(1f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator Battle_ExactPointBudget_ShowsZeroRemainingPoints()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            codeInput.text =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; }";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            codeInput.text =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; " +
                "public Mago(int dano, int vida, int alcance, int iniciativa, int velocidadeAtaque) { " +
                "this.vida = vida; this.dano = dano; this.alcance = alcance; " +
                "this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque; } } " +
                "Mago heroi = new Mago(5, 5, 5, 5, 5);";
            battleButton.onClick.Invoke();
            yield return null;

            TMP_Text stats = FindSceneComponent<TMP_Text>("MagoStatsText");
            Assert.That(stats.text, Does.Contain("Pontos: 25/25"));
        }

        [UnityTest]
        public IEnumerator MagoConstruction_ThreeValidatedTasks_EndWithSavedProgressAndMappedMago()
        {
            codeInput.text = "public class Bruxo {}";
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(hintText.text, Does.StartWith("DICA"));

            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            codeInput.text =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; }";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            const string approvedCode =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; " +
                "public Mago(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) { " +
                "this.vida = vida; this.dano = dano; this.alcance = alcance; " +
                "this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque; } } " +
                "Mago heroi = new Mago(5, 7, 3, 4, 2);";
            codeInput.text = approvedCode;
            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Does.Contain("O Mago ganhou vida!"));
            Assert.That(nextBattleButton.interactable, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text,
                Does.Contain("Vida: 5"));
            Assert.That(File.Exists(progressSavePath), Is.True);

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo(approvedCode));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Does.Contain("O Mago ganhou vida!"));
            Assert.That(FindSceneComponent<TMP_Text>("MagoStatsText").text,
                Does.Contain("Pontos: 21/25"));
        }

        [UnityTest]
        public IEnumerator FirstEnemyBattle_BonecoCanBeDefeatedAndReviewSurvivesReload()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            codeInput.text =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; }";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            const string magoCode =
                "public class Mago { private int vida; private int dano; " +
                "private int alcance; private int iniciativa; private int velocidadeAtaque; " +
                "public Mago(int vida, int dano, int alcance, int iniciativa, int velocidadeAtaque) { " +
                "this.vida = vida; this.dano = dano; this.alcance = alcance; " +
                "this.iniciativa = iniciativa; this.velocidadeAtaque = velocidadeAtaque; } } " +
                "Mago heroi = new Mago(4, 3, 15, 1, 2);";
            codeInput.text = magoCode;
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(nextBattleButton.interactable, Is.True);
            yield return ContinueThroughMap();

            const string setters =
                " public void setVida(int vida) { this.vida = vida; } " +
                "public void setDano(int dano) { this.dano = dano; } " +
                "public void setAlcance(int alcance) { this.alcance = alcance; } " +
                "public void setIniciativa(int iniciativa) { this.iniciativa = iniciativa; } " +
                "public void setVelocidadeAtaque(int velocidadeAtaque) { this.velocidadeAtaque = velocidadeAtaque; } ";
            string setterCode = magoCode.Replace("} Mago heroi", setters + "} Mago heroi");
            Assert.That(FindSceneComponent<Button>("CodeBlockButton1").interactable, Is.True);
            Assert.That(FindSceneComponent<Button>("CodeBlockButton2").interactable, Is.True,
                "Os blocos permanecem editáveis também na etapa de setters.");
            Assert.That(codeInput.interactable, Is.True,
                "A etapa de setters deve abrir no Mago e aceitar a implementação dos métodos.");
            Assert.That(codeInput.readOnly, Is.False,
                "O campo de código não deve ser somente leitura na etapa dos setters.");
            codeInput.text = setterCode;
            Assert.That(codeInput.text, Is.EqualTo(setterCode),
                "O bloco do Mago deve continuar editável enquanto o jogador implementa os setters.");
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(nextBattleButton.interactable, Is.True);
            yield return ContinueThroughMap();

            Assert.That(titleText.text, Is.EqualTo("Surge um inimigo"));
            Assert.That(FindSceneComponent<Button>("OpenGrimoireButton").gameObject.activeInHierarchy, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("ObjectiveText").text, Does.Contain("Boneco de Treinamento"));
            Assert.That(FindSceneComponent<TMP_Text>("TutorialStepText").gameObject.activeInHierarchy, Is.False,
                "A fase 5 deve consultar o grimório compartilhado, sem o tutorial com código pronto.");
            Assert.That(battleProgressText.text, Does.Contain("Batalha 5/9"));
            Assert.That(FindSceneComponent<Button>("CodeBlockButton2").interactable, Is.True);
            Assert.That(FindSceneComponent<Button>("CodeBlockButton1").interactable, Is.True,
                "O bloco do Mago não deve ser bloqueado depois que os setters forem aprovados.");
            Assert.That(codeInput.interactable, Is.True,
                "A etapa do Inimigo precisa abrir diretamente no bloco que pode ser editado.");
            Assert.That(FindSceneComponent<Button>("PreparationWorkspaceButton").interactable, Is.True,
                "A redistribuição do Mago deve estar disponível depois da etapa dos setters.");
            Assert.That(victoryOverlay.activeSelf, Is.False);
            FindSceneComponent<Button>("CodeBlockButton1").onClick.Invoke();
            Assert.That(codeInput.interactable, Is.True,
                "O jogador deve conseguir voltar ao bloco do Mago na etapa do Inimigo.");
            string updatedMagoCode = setterCode.Replace("private int dano;",
                "private int dano    ;");
            codeInput.text = updatedMagoCode;
            Assert.That(codeInput.text, Is.EqualTo(updatedMagoCode),
                "O código do Mago deve permanecer livremente editável em etapas posteriores.");
            codeInput.text = setterCode;
            FindSceneComponent<Button>("PreparationWorkspaceButton").onClick.Invoke();
            Assert.That(codeInput.interactable, Is.True,
                "O bloco Ajustes precisa aceitar chamadas aos setters já declarados.");
            codeInput.text = "heroi.setAlcance(5);";
            Assert.That(codeInput.text, Is.EqualTo("heroi.setAlcance(5);"));
            const string enemyCode =
                "public class Inimigo { private String nome; private int vida; " +
                "private String elemento; public Inimigo(String nome, int vida, String elemento) { " +
                "this.nome = nome; this.vida = vida; this.elemento = elemento; } " +
                "public String getElemento() { return elemento; } } " +
                "Inimigo boneco = new Inimigo(\"Boneco de Treinamento\", 10, \"neutro\");";
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            codeInput.text = enemyCode;
            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(GameObject.Find("EnemyMarker-boneco"), Is.Not.Null);
            Assert.That(FindSceneObject("CombatActionPanel").activeSelf, Is.True);
            for (int tick = 0; tick < 200 && !victoryOverlay.activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();
            var combatEngine = (CombatEngine)typeof(GameplayBootstrapper).GetField(
                "combat", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            Assert.That(combatEngine, Is.Not.Null);
            Assert.That(combatEngine.Outcome, Is.EqualTo(CombatOutcome.Victory),
                "O motor deve derrotar o Boneco antes de esperar os efeitos visuais.");
            float presentationDeadline = Time.realtimeSinceStartup + 5f;
            while (!victoryOverlay.activeSelf && Time.realtimeSinceStartup < presentationDeadline)
                yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Is.EqualTo("Adversário derrotado!"));
            Assert.That(nextBattleButton.interactable, Is.True);

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            Assert.That(FindSceneComponent<TMP_Text>("Title").text,
                Is.EqualTo("Surge um inimigo"));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(GameObject.Find("EnemyMarker-boneco"), Is.Not.Null);
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo(enemyCode));
            PhaseOneSaveData saved = JsonUtility.FromJson<PhaseOneSaveData>(
                File.ReadAllText(progressSavePath));
            Assert.That(saved.sourceBlocks[0], Is.EqualTo(setterCode));
            Assert.That(saved.sourceBlocks[1], Is.EqualTo(enemyCode));
        }

        [UnityTest]
        public IEnumerator FirstMagic_AfterBonecoVictoryCanBeLearnedAndRestored()
        {
            yield return FirstEnemyBattle_BonecoCanBeDefeatedAndReviewSurvivesReload();
            bootstrapper = Object.FindFirstObjectByType<GameplayBootstrapper>();
            codeInput = FindSceneComponent<TMP_InputField>("CodeInput");
            titleText = FindSceneComponent<TMP_Text>("Title");
            battleProgressText = FindSceneComponent<TMP_Text>("BattleProgressText");
            feedbackText = FindSceneComponent<TMP_Text>("FeedbackText");
            victoryOverlay = FindSceneObject("VictoryOverlay");
            nextBattleButton = FindSceneComponent<Button>("NextBattleButton");
            battleButton = FindSceneComponent<Button>("BattleButton");
            yield return ContinueThroughMap();
            Assert.That(titleText.text, Is.EqualTo("Primeira magia"));
            Assert.That(battleProgressText.text, Does.Contain("Batalha 6/9"));
            Assert.That(codeInput.interactable, Is.True);
            Assert.That(codeInput.text, Does.Contain("public class Mago"));
            string previousCode = codeInput.text;
            string spellCode = previousCode.Replace("} Mago heroi",
                " public void lancarMagia(Inimigo alvo) {} } Mago heroi");
            codeInput.text = spellCode;
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.False);
            Assert.That(feedbackText.text, Does.Contain("chame heroi.lancarMagia(boneco)"));
            codeInput.text = spellCode + " heroi.lancarMagia(boneco);";
            battleButton.onClick.Invoke();
            yield return null;
            for (int tick = 0; tick < 200 && !victoryOverlay.activeSelf; tick++)
                bootstrapper.AdvanceCombatTick();
            float deadline = Time.realtimeSinceStartup + 5f;
            while (!victoryOverlay.activeSelf && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_Text>("VictoryTitleText").text,
                Is.EqualTo("A primeira magia funcionou!"));
            Assert.That(nextBattleButton.interactable, Is.True);
            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            Assert.That(FindSceneComponent<TMP_Text>("Title").text, Is.EqualTo("Primeira magia"));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo(spellCode + " heroi.lancarMagia(boneco);"));
        }
        [UnityTest]
        public IEnumerator ElementalLessons_PiromanteAndGolemCanBeCompletedAndRestored()
        {
            yield return FirstMagic_AfterBonecoVictoryCanBeLearnedAndRestored();
            bootstrapper = Object.FindFirstObjectByType<GameplayBootstrapper>();
            codeInput = FindSceneComponent<TMP_InputField>("CodeInput");
            battleButton = FindSceneComponent<Button>("BattleButton");
            feedbackText = FindSceneComponent<TMP_Text>("FeedbackText");
            victoryOverlay = FindSceneObject("VictoryOverlay");
            yield return ContinueThroughMap();
            Assert.That(FindSceneComponent<TMP_Text>("Title").text, Is.EqualTo("Especialização elemental"));
            string baseCode = codeInput.text;
            codeInput.text = baseCode + " public class Piromante extends Inimigo {}";
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.False);
            Assert.That(feedbackText.text, Does.Contain("classe base").And.Contain("Mago").And.Not.Contain("INHERIT001"));
            string inherited = baseCode + " public class Piromante extends Mago {}";
            codeInput.text = inherited;
            battleButton.onClick.Invoke();
            yield return null;
            CombatEngine engine = (CombatEngine)typeof(GameplayBootstrapper).GetField(
                "combat", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            Assert.That(engine, Is.Not.Null);
            for (int tick = 0; tick < 200 && engine.Outcome == CombatOutcome.InProgress; tick++)
                bootstrapper.AdvanceCombatTick();
            Assert.That(engine.WizardForm, Is.EqualTo("piromante"));
            Assert.That(engine.Outcome, Is.EqualTo(CombatOutcome.Victory));
            Assert.That(FindSceneObject("WizardSpawnPoint").transform.childCount, Is.EqualTo(1));
            float deadline = Time.realtimeSinceStartup + 5f;
            while (!victoryOverlay.activeSelf && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.True);
            yield return ContinueThroughMap();
            Assert.That(FindSceneComponent<TMP_Text>("Title").text, Is.EqualTo("Cada Mago, uma magia"));
            string overrideCode = inherited.Replace("public class Piromante extends Mago {}",
                "public class Piromante extends Mago { @Override public void lancarMagia(Inimigo alvo) { super.lancarMagia(alvo); } }")
                .Replace("lancarMagia(boneco)", "lancarMagia(golem)");
            codeInput.text = overrideCode;
            FindSceneComponent<Button>("CodeBlockButton2").onClick.Invoke();
            Assert.That(codeInput.interactable, Is.True);
            string golemCode = codeInput.text.Replace("Inimigo boneco", "Inimigo golem")
                .Replace("Boneco de Treinamento", "Golem de Gelo")
                .Replace("10, \"neutro\"", "12, \"gelo\"");
            codeInput.text = golemCode;
            battleButton.onClick.Invoke();
            yield return null;
            engine = (CombatEngine)typeof(GameplayBootstrapper).GetField(
                "combat", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrapper);
            Assert.That(engine, Is.Not.Null, feedbackText.text);
            bool fireHit = false;
            for (int tick = 0; tick < 200 && engine.Outcome == CombatOutcome.InProgress; tick++)
            {
                bootstrapper.AdvanceCombatTick();
                foreach (var action in engine.EventsThisTick)
                    fireHit |= action.Actor == "Mago" && action.Kind == CombatEventKind.Hit && action.Element == CombatElement.Fire;
            }
            Assert.That(fireHit, Is.True);
            Assert.That(engine.Outcome, Is.EqualTo(CombatOutcome.Victory));
            deadline = Time.realtimeSinceStartup + 5f;
            while (!victoryOverlay.activeSelf && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(victoryOverlay.activeSelf, Is.True);
            Assert.That(FindSceneComponent<Button>("NextBattleButton").interactable, Is.True);
            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;
            Assert.That(FindSceneComponent<TMP_Text>("Title").text, Is.EqualTo("Cada Mago, uma magia"));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text, Is.EqualTo(golemCode));
            yield return ContinueThroughMap();
            Assert.That(FindSceneComponent<TMP_Text>("Title").text, Is.EqualTo("Batalha final"));
            Assert.That(FindSceneComponent<TMP_Text>("BattleProgressText").text, Does.Contain("9/9"));
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").interactable, Is.True);
        }
        [UnityTest]
        public IEnumerator PhaseOne_ReloadAfterFirstVictory_PreservesReviewAndCanAdvance()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            Assert.That(FindSceneComponent<TMP_Text>("Title").text,
                Is.EqualTo("O nascimento do Mago"));
            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo("public class Mago {}"));
            Assert.That(FindSceneObject("VictoryOverlay").activeSelf, Is.True);
            Assert.That(FindSceneObject("WizardSpawnPoint").transform.childCount,
                Is.EqualTo(1));
            FindSceneComponent<Button>("NextBattleButton").onClick.Invoke();
            Assert.That(FindSceneComponent<TMP_Text>("Title").text,
                Is.EqualTo("Estado protegido"));
        }

        [UnityTest]
        public IEnumerator PhaseOne_ReloadAfterRestart_KeepsArenaClearedAndEditorCode()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            var field = typeof(GameplayBootstrapper).GetField(
                "learningFlowPresenter",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            object flow = field.GetValue(bootstrapper);
            bool restarted = (bool)flow.GetType().GetMethod("RestartCurrentBattle")
                .Invoke(flow, null);
            Assert.That(restarted, Is.True);
            Assert.That(wizardSpawnPoint.GetChild(0).gameObject.activeSelf, Is.False);

            SceneManager.LoadScene("MainScene", LoadSceneMode.Single);
            yield return null;

            Assert.That(FindSceneComponent<TMP_InputField>("CodeInput").text,
                Is.EqualTo("public class Mago {}"));
            Transform restoredSpawn = FindSceneObject("WizardSpawnPoint").transform;
            Assert.That(restoredSpawn.childCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Edit_InvalidCodeAfterApprovedClass_KeepsSilhouetteVisible()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            yield return ContinueThroughMap();

            codeInput.text = "public class Bruxo {}";
            yield return null;

            AssertWizardAtSpawn(active: true);
        }

        [UnityTest]
        public IEnumerator Battle_InvalidDeclarationAfterSuccess_ShowsErrorAndPreservesApprovedSilhouette()
        {
            codeInput.text = "public class Mago {}";
            battleButton.onClick.Invoke();
            yield return null;
            codeInput.text = "public class Bruxo {}";

            battleButton.onClick.Invoke();
            yield return null;

            Assert.That(feedbackText.text, Does.Contain("'Bruxo'").And.Contain("Use 'Mago'.").And.Not.Contain("CLASS001"));
            AssertWizardAtSpawn(active: true);
            Assert.That(codeInput.text, Is.EqualTo("public class Bruxo {}"));
        }

        [UnityTest]
        public IEnumerator Edit_AfterBattleError_ClearsStaleFeedbackWithoutShowingAnotherError()
        {
            codeInput.text = "public class Bruxo {}";
            battleButton.onClick.Invoke();
            yield return null;
            Assert.That(feedbackText.text, Does.Contain("'Bruxo'").And.Contain("Use 'Mago'.").And.Not.Contain("CLASS001"));

            codeInput.text = "public class Mago {";
            yield return null;

            Assert.That(feedbackText.text, Is.Empty);
            AssertWizardAtSpawn(active: false);
        }

        private void AssertWizardAtSpawn(bool active)
        {
            if (!active && wizardSpawnPoint.childCount == 0)
            {
                return;
            }

            Assert.That(wizardSpawnPoint.childCount, Is.EqualTo(1));
            Transform wizard = wizardSpawnPoint.GetChild(0);
            Assert.That(wizard.name, Does.StartWith("Mago"));
            Assert.That(arenaCamera.WorldToViewportPoint(wizard.position).x, Is.LessThan(0.08f));
            Assert.That(wizard.gameObject.activeSelf, Is.EqualTo(active));
            Assert.That(wizard.GetComponentsInChildren<SpriteRenderer>(true), Has.Length.EqualTo(1));
        }

        private void AssertWizardViewportPosition(Vector2 expected)
        {
            Vector3 viewportPosition = arenaCamera.WorldToViewportPoint(wizardSpawnPoint.position);
            Assert.That(viewportPosition.x, Is.EqualTo(expected.x).Within(0.001f));
            Assert.That(viewportPosition.y, Is.EqualTo(expected.y).Within(0.001f));
        }

        private static T FindSceneComponent<T>(string objectName) where T : Component
        {
            GameObject sceneObject = FindSceneObject(objectName);
            T component = sceneObject.GetComponent<T>();
            Assert.That(component, Is.Not.Null, $"{objectName} deve possuir {typeof(T).Name}.");
            return component;
        }

        private static GameObject FindSceneObject(string objectName)
        {
            GameObject sceneObject = FindSceneObjectOrNull(objectName);
            if (sceneObject != null)
            {
                return sceneObject;
            }

            Assert.Fail($"Objeto {objectName} não encontrado na cena.");
            return null;
        }

        private static GameObject FindSceneObjectOrNull(string objectName)
        {
            Transform[] transforms = Object.FindObjectsByType<Transform>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            foreach (Transform candidate in transforms)
            {
                if (candidate.name == objectName)
                {
                    return candidate.gameObject;
                }
            }

            return null;
        }
    }
}
