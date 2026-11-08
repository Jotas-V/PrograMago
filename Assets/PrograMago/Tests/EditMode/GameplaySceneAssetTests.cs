using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using PrograMago.Domain;

namespace PrograMago.Tests.UnityIntegration
{
    public sealed class GameplaySceneAssetTests
    {
        private const string ScenePath = "Assets/Scenes/MainScene.unity";

        private Scene scene;

        [SetUp]
        public void OpenGameplayScene()
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        }

        [TearDown]
        public void CloseGameplayScene()
        {
            if (scene.IsValid())
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void Scene_SavesCurrentFontNavigationAndIntroductionBeforePlay()
        {
            var font = AssetDatabase.LoadMainAssetAtPath("Assets/PrograMago/Resources/Fonts/PixelCode SDF.asset");
            foreach (var text in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))) {
                if (text == null || text.GetType().Name != "TextMeshProUGUI") continue;
                Assert.That(new SerializedObject(text).FindProperty("m_fontAsset").objectReferenceValue,
                    Is.SameAs(font), text.name + " deve mostrar a fonte final no Editor.");
            }
            foreach (string name in new[] { "GameIntroduction", "IntroductionClickSurface", "IntroductionHelpButton", "OpenLevelMapButton" })
                Assert.That(FindSceneObjectOrNull(name), Is.Not.Null, name + " deve estar salvo na cena.");
            Assert.That(FindSceneObject("GameIntroduction").GetComponent<Canvas>().enabled, Is.False);
            Assert.That(FindSceneObject("OpenGrimoireButton").transform.parent.GetComponent<UnityEngine.UI.VerticalLayoutGroup>(), Is.Not.Null);
            Assert.That(FindSceneObject("BonecoPreview").GetComponent<SpriteRenderer>().sprite.name,
                Does.Not.Contain("UISprite"), "A prévia deve usar arte de personagem.");
        }

        [Test]
        public void Scene_HealthBarsAreSavedAndAuthoringDoesNotDuplicateThem()
        {
            var owner=FindBehaviourWithProperty("codeInput");
            var property=new SerializedObject(owner).FindProperty("actorHealthBars");
            Assert.That(property,Is.Not.Null);
            Assert.That(property.arraySize,Is.EqualTo(16));
            var before=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Count();
            owner.GetType().GetMethod("PrepareHealthBars").Invoke(owner,null);
            var after=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Count();
            Assert.That(after,Is.EqualTo(before));
            for(int i=0;i<property.arraySize;i++) {
                var bar=property.GetArrayElementAtIndex(i).objectReferenceValue as Component;
                Assert.That(bar,Is.Not.Null);
                Assert.That(bar.gameObject.activeSelf,Is.False);
                Assert.That(bar.GetComponentsInChildren<UnityEngine.UI.Graphic>(true).All(graphic=>!graphic.raycastTarget),Is.True);
            }
        }

        [Test]
        public void Scene_TutorialSurfaceStaysTransparentAfterPresentationRefresh()
        {
            var surface = FindSceneObject("IntroductionClickSurface");
            var image = surface.GetComponent<UnityEngine.UI.Image>();
            Assert.That(image.color.a,Is.Zero,"A transparência precisa estar salva na cena.");
            FindBehaviourWithProperty("codeInput").GetType().GetMethod("PrepareScenePresentation")
                .Invoke(FindBehaviourWithProperty("codeInput"),null);
            Assert.That(image.color.a,Is.Zero,"O tema genérico não pode cobrir o tutorial.");
            Assert.That(image.sprite,Is.Null);
            Assert.That(surface.GetComponent<UnityEngine.UI.Button>().transition,Is.EqualTo(UnityEngine.UI.Selectable.Transition.None));
            foreach(var component in surface.GetComponentsInChildren<MonoBehaviour>(true))
                if(component!=null && component.GetType().Name=="PaperPanelBorder") Assert.That(component.enabled,Is.False);
        }

        [Test]
        public void Scene_GrimoireHasNoButtonBackgroundOrBorder()
        {
            var book = FindSceneObject("OpenGrimoireButton");
            foreach (var graphic in book.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                if (graphic.name != "GrimoireBookIcon")
                    Assert.That(graphic.color.a, Is.Zero, graphic.name + " não deve desenhar um fundo.");
            foreach (var component in book.GetComponentsInChildren<MonoBehaviour>(true))
                if (component != null && component.GetType().Name == "PaperPanelBorder")
                    Assert.That(component.enabled, Is.False);
        }

        [Test]
        public void Scene_DefeatModalIsAuthoredWithoutLegacyEditExit()
        {
            var overlay = FindSceneObject("CombatDefeatOverlay").GetComponent<RectTransform>();
            Assert.That(overlay.parent.GetComponent<Canvas>(), Is.Not.Null);
            Assert.That(FindSceneObject("CombatDefeatCard").transform.parent, Is.SameAs(overlay));
            Assert.That(FindSceneObject("CombatDefeatBody"), Is.Not.Null);
            Assert.That(FindSceneObjectOrNull("EditAfterDefeatButton"), Is.Null);
            Assert.That(overlay.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void Scene_PersistsArenaTimelineAndTutorialBeforePlay()
        {
            foreach (string name in new[] { "ForestBackdrop0", "ForestBackdrop1", "ArenaCells",
                "CodeTimeline", "DefinitionBlocks", "CodeBlockButton1", "MethodsWorkspaceButton",
                "PreparationWorkspaceButton", "CombatAction1", "EnemyGuidePanel", "PauseCombatButton" })
                Assert.That(FindSceneObjectOrNull(name), Is.Not.Null, name + " deve existir fora do Play.");
            Assert.That(FindSceneObject("ArenaCells").transform.childCount, Is.EqualTo(16));
        }

        [Test]
        public void Scene_KeepsSelectorsAndSingleAttackInTheBottomTimeline()
        {
            Transform content = FindSceneObject("CodeTimeline").transform.Find("Viewport/Content");
            GameObject definitions = FindSceneObject("DefinitionBlocks");
            GameObject actions = FindSceneObject("CombatActionPanel");

            Assert.That(definitions.transform.parent, Is.SameAs(content));
            Assert.That(actions.transform.parent, Is.SameAs(content));
            Assert.That(ReadString(FindSceneObject("CombatAction1Label"), "m_text"),
                Is.EqualTo("1 · Atacar"));
            Assert.That(FindSceneObject("AddCombatBlockButton").activeSelf, Is.False);
            Assert.That(FindSceneObject("RemoveCombatBlockButton").activeSelf, Is.False);
        }

        [Test]
        public void Scene_CodeToolbarSeparatesPhaseFilesFromWizardConfiguration()
        {
            Assert.That(ReadString(FindSceneObject("CodeBlockButton1Label"), "m_text"), Is.EqualTo("1 · Mago"));
            Assert.That(ReadString(FindSceneObject("CodeBlockButton2Label"), "m_text"), Is.EqualTo("2 · Inimigo"));
            Assert.That(ReadString(FindSceneObject("CodeBlockButton3Label"), "m_text"), Is.EqualTo("3 · Estratégia"));
            Assert.That(ReadString(FindSceneObject("PhaseCodeGroupTitle"), "m_text"), Is.EqualTo("BLOCOS DE CÓDIGO"));
            Assert.That(ReadString(FindSceneObject("WizardConfigGroupTitle"), "m_text"), Is.EqualTo("AJUSTES"));

            Rect thirdFile = WorldRect(FindSceneObject("CodeBlockButton3"));
            Assert.That(thirdFile.Overlaps(WorldRect(FindSceneObject("MethodsWorkspaceButton"))), Is.False);
            Assert.That(thirdFile.Overlaps(WorldRect(FindSceneObject("PreparationWorkspaceButton"))), Is.False);
            Assert.That(FindSceneObject("MethodsWorkspaceButton").activeSelf, Is.False);
            Assert.That(FindSceneObject("ApproveMethodButton").activeSelf, Is.False);
            Assert.That(ReadString(FindSceneObject("PreparationWorkspaceButtonLabel"), "m_text"), Is.EqualTo("Ajustes"));
        }
        [Test]
        public void Scene_PreparingPresentationAgainReusesAuthoredObjects()
        {
            var bootstrapper = FindBehaviourWithProperty("codeInput");
            GameObject timeline = FindSceneObject("CodeTimeline");
            int count = scene.GetRootGameObjects().Sum(root => root.GetComponentsInChildren<Transform>(true).Count(item => !item.name.StartsWith("TMP SubMeshUI", StringComparison.Ordinal)));
            bootstrapper.GetType().GetMethod("PrepareScenePresentation").Invoke(bootstrapper, null);
            Assert.That(FindSceneObject("CodeTimeline"), Is.SameAs(timeline));
            Assert.That(scene.GetRootGameObjects().Sum(root => root.GetComponentsInChildren<Transform>(true).Count(item => !item.name.StartsWith("TMP SubMeshUI", StringComparison.Ordinal))), Is.EqualTo(count));
            Assert.That(bootstrapper.GetType().GetProperty("CurrentMago").GetValue(bootstrapper), Is.Null);
            Assert.That(FindSceneObject("ArenaEditorPreview").tag, Is.EqualTo("EditorOnly"));
        }
        [Test]
        public void Scene_PersistsBattleButtonAndBootstrapReferences()
        {
            GameObject codeInput = FindSceneObject("CodeInput");
            GameObject feedbackText = FindSceneObject("FeedbackText");
            GameObject battleButton = FindSceneObject("BattleButton");
            GameObject wizardSpawnPoint = FindSceneObject("WizardSpawnPoint");
            GameObject arenaFrame = FindSceneObject("ArenaFrame");
            GameObject mainCamera = FindSceneObject("Main Camera");
            MonoBehaviour bootstrapper = FindBehaviourWithProperty("codeInput");
            var serializedBootstrapper = new SerializedObject(bootstrapper);

            Assert.That(
                serializedBootstrapper.FindProperty("codeInput").objectReferenceValue,
                Is.SameAs(FindBehaviourWithProperty(codeInput, "m_ReadOnly")));
            Assert.That(
                serializedBootstrapper.FindProperty("feedbackText").objectReferenceValue,
                Is.SameAs(FindBehaviourWithProperty(feedbackText, "m_text")));
            Assert.That(
                serializedBootstrapper.FindProperty("battleButton").objectReferenceValue,
                Is.SameAs(FindBehaviourWithProperty(battleButton, "m_OnClick")));
            Assert.That(
                serializedBootstrapper.FindProperty("wizardSpawnPoint").objectReferenceValue,
                Is.SameAs(wizardSpawnPoint.transform));
            Assert.That(
                serializedBootstrapper.FindProperty("arenaFrame")?.objectReferenceValue,
                Is.SameAs(arenaFrame.GetComponent<RectTransform>()));

            SerializedProperty arenaCamera = serializedBootstrapper.FindProperty("arenaCamera");
            SerializedProperty wizardViewportPosition = serializedBootstrapper.FindProperty("wizardViewportPosition");
            Assert.That(arenaCamera, Is.Not.Null);
            Assert.That(arenaCamera.objectReferenceValue, Is.SameAs(mainCamera.GetComponent<Camera>()));
            Assert.That(wizardViewportPosition, Is.Not.Null);
            Assert.That(wizardViewportPosition.vector2Value, Is.EqualTo(new Vector2(0.1f, 0.85f)));

            var wizardPrefab = serializedBootstrapper.FindProperty("wizardPrefab").objectReferenceValue as GameObject;
            Assert.That(wizardPrefab, Is.Not.Null);
            Assert.That(AssetDatabase.GetAssetPath(wizardPrefab), Is.EqualTo("Assets/PrograMago/Prefabs/Mago.prefab"));
        }

        [Test]
        public void TutorialPanel_PreviewsCombatLessonWithoutLoadingPlayerProgress()
        {
            GameObject panel = FindSceneObject("TutorialPanel");
            GameObject title = FindSceneObject("Title");
            GameObject objective = FindSceneObject("ObjectiveText");
            GameObject feedback = FindSceneObject("FeedbackText");

            Assert.That(title.transform.parent, Is.SameAs(panel.transform));
            Assert.That(objective.transform.parent, Is.SameAs(panel.transform));
            Assert.That(feedback.transform.parent, Is.SameAs(panel.transform));
            Assert.That(ReadString(title, "m_text"), Is.EqualTo("O nascimento do Mago"));
            Assert.That(
                ReadString(objective, "m_text"),
                Does.Contain("Mago"));
            Assert.That(ReadString(feedback, "m_text"), Is.Empty);
            AssertContainedByPanel(title, panel);
            AssertContainedByPanel(objective, panel);
            AssertContainedByPanel(feedback, panel);
        }

        [Test]
        public void TutorialTexts_DoNotCaptureEditorRaycasts()
        {
            Assert.That(ReadBool(FindSceneObject("Title"), "m_RaycastTarget"), Is.False);
            Assert.That(ReadBool(FindSceneObject("ObjectiveText"), "m_RaycastTarget"), Is.False);
            Assert.That(ReadBool(FindSceneObject("FeedbackText"), "m_RaycastTarget"), Is.False);
        }

        [Test]
        public void CodeInput_IsEditableAndConfiguredForMultipleLinesInScene()
        {
            GameObject codeInput = FindSceneObject("CodeInput");
            MonoBehaviour input = FindBehaviourWithProperty(codeInput, "m_ReadOnly");
            var serializedInput = new SerializedObject(input);

            Assert.That(serializedInput.FindProperty("m_Interactable").boolValue, Is.True);
            Assert.That(serializedInput.FindProperty("m_ReadOnly").boolValue, Is.False);
            Assert.That(serializedInput.FindProperty("m_LineType").enumValueIndex, Is.EqualTo(2));
            Assert.That(serializedInput.FindProperty("m_Text").stringValue, Is.Empty);
        }

        [Test]
        public void BattleButton_IsPartOfCodeEditorAndUsesExpectedLabel()
        {
            GameObject editorPanel = FindSceneObject("CodeEditorPanel");
            GameObject battleButton = FindSceneObject("BattleButton");

            Assert.That(battleButton.transform.parent, Is.SameAs(editorPanel.transform));
            Assert.That(ReadString(FindSceneObject("BattleButtonLabel"), "m_text"), Is.EqualTo("Validar código"));
        }

        [Test]
        public void WizardSpawnPoint_IsPreservedEmptyAndUsesWizardPrefabWithFootAnchor()
        {
            GameObject spawnPoint = FindSceneObject("WizardSpawnPoint");
            MonoBehaviour bootstrapper = FindBehaviourWithProperty("wizardSpawnPoint");
            var serializedBootstrapper = new SerializedObject(bootstrapper);
            var wizardPrefab = serializedBootstrapper.FindProperty("wizardPrefab").objectReferenceValue as GameObject;

            Assert.That(spawnPoint.transform.parent.name, Is.EqualTo("ArenaWorld"));
            Assert.That(spawnPoint.transform.childCount, Is.Zero);
            Assert.That(FindSceneObjectOrNull("WizardPlaceholder"), Is.Null);
            Assert.That(FindSceneObjectOrNull("WizardWorldAnchor"), Is.Null);
            Assert.That(wizardPrefab, Is.Not.Null);
            Assert.That(wizardPrefab.name, Is.EqualTo("Mago"));
            Assert.That(wizardPrefab.transform.Find("CombatFootAnchor"), Is.Not.Null);
            Assert.That(wizardPrefab.GetComponentsInChildren<SpriteRenderer>(), Has.Length.EqualTo(1));
            Assert.That(wizardPrefab.GetComponent<SpriteRenderer>().sprite, Is.Not.Null);
        }

        [Test]
        public void MagoPrefab_UsesProjectPixelArtWithPointFiltering()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/PrograMago/Prefabs/Mago.prefab");
            Sprite sprite = prefab.GetComponent<SpriteRenderer>().sprite;

            Assert.That(AssetDatabase.GetAssetPath(sprite),
                Is.EqualTo("Assets/PrograMago/Art/Mago-pixel.png"));
            Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
        }

        [Test]
        public void CanvasAndPanels_UseResponsiveAnchors()
        {
            GameObject canvas = FindSceneObject("Canvas");
            MonoBehaviour scaler = FindBehaviourWithProperty(canvas, "m_UiScaleMode");
            var serializedScaler = new SerializedObject(scaler);

            Assert.That(serializedScaler.FindProperty("m_UiScaleMode").enumValueIndex, Is.EqualTo(1));
            Assert.That(serializedScaler.FindProperty("m_ReferenceResolution").vector2Value, Is.EqualTo(new Vector2(1920f, 1080f)));
            Assert.That(serializedScaler.FindProperty("m_MatchWidthOrHeight").floatValue, Is.EqualTo(0.5f).Within(0.001f));

            AssertRectAnchors(FindSceneObject("ArenaFrame"), new Vector2(0f, 0.70f), Vector2.one);
            AssertRectAnchors(FindSceneObject("BottomArea"), Vector2.zero, new Vector2(1f, 0.70f));
            AssertRectAnchors(FindSceneObject("CodeEditorPanel"), Vector2.zero, new Vector2(0.75f, 1f));
            AssertRectAnchors(FindSceneObject("TutorialPanel"), new Vector2(0.75f, 0f), Vector2.one);
        }

        [Test]
        public void UnityAssembly_ExposesLearningPathAsset()
        {
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .SingleOrDefault(type => type != null);

            Assert.That(assetType, Is.Not.Null);
            Assert.That(typeof(ScriptableObject).IsAssignableFrom(assetType), Is.True);
        }

        [Test]
        public void LearningPathAsset_ExposesSerializedBattlesAndDomainConversion()
        {
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            var asset = ScriptableObject.CreateInstance(assetType);
            var serializedAsset = new SerializedObject(asset);

            SerializedProperty battles = serializedAsset.FindProperty("battles");
            System.Reflection.MethodInfo toDomain = assetType.GetMethod("ToDomain");

            Assert.That(battles, Is.Not.Null);
            Assert.That(battles.isArray, Is.True);
            Assert.That(toDomain, Is.Not.Null);
            Assert.That(toDomain.ReturnType, Is.EqualTo(typeof(LearningPath)));
            UnityEngine.Object.DestroyImmediate(asset);
        }

        [Test]
        public void LearningPathAsset_ContainsNineApprovedPedagogicalStages()
        {
            const string assetPath = "Assets/PrograMago/Content/LearningPath.asset";
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(assetPath, assetType);

            Assert.That(asset, Is.Not.Null);
            var path = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);

            Assert.That(path, Is.Not.Null);
            Assert.That(path.Battles, Has.Count.EqualTo(9));
            Assert.That(path.Battles.Select(battle => battle.Id), Is.EqualTo(new[]
            {
                "mago-class",
                "mago-private-state",
                "mago-constructor-object",
                "mago-setters",
                "enemy-object",
                "first-spell-method",
                "elemental-inheritance",
                "spell-override",
                "final-polymorphism"
            }));
            Assert.That(path.Battles.Select(battle => battle.Chapter), Is.EqualTo(new[]
            {
                1, 1, 1, 1, 2, 2, 3, 3, 4
            }));
            Assert.That(path.Battles.Select(battle => battle.Criterion), Is.EqualTo(new[]
            {
                ValidationCriterion.DeclareMagoClass,
                ValidationCriterion.AddPrivateAttributes,
                ValidationCriterion.ConstructAndInstantiateMago,
                ValidationCriterion.AddMagoSetters,
                ValidationCriterion.ConstructAndInstantiateEnemy,
                ValidationCriterion.DefineAndCallSpellMethod,
                ValidationCriterion.ExtendMago,
                ValidationCriterion.OverrideSpellWithSuper,
                ValidationCriterion.UsePolymorphicMagoReference
            }));
            Assert.That(path.Battles.Select(battle => battle.CompletionMode), Is.EqualTo(new[]
            {
                BattleCompletionMode.OnCodeValidated,
                BattleCompletionMode.OnCodeValidated,
                BattleCompletionMode.OnCodeValidated,
                BattleCompletionMode.OnCodeValidated,
                BattleCompletionMode.OnCombatVictory,
                BattleCompletionMode.OnCombatVictory,
                BattleCompletionMode.OnCombatVictory,
                BattleCompletionMode.OnCombatVictory,
                BattleCompletionMode.OnCombatVictory
            }));
            Assert.That(path.Battles.All(battle => battle.Hints.Count == 4), Is.True);
            Assert.That(path.Battles.All(battle =>
                !string.IsNullOrWhiteSpace(battle.Lesson.Title) &&
                !string.IsNullOrWhiteSpace(battle.Lesson.WhatItIs) &&
                !string.IsNullOrWhiteSpace(battle.Lesson.Purpose) &&
                !string.IsNullOrWhiteSpace(battle.Lesson.UsageExample) &&
                !string.IsNullOrWhiteSpace(battle.Lesson.GameEffect) &&
                !string.IsNullOrWhiteSpace(battle.Lesson.Task) &&
                !string.IsNullOrWhiteSpace(battle.Victory.Review)), Is.True);
        }

        [Test]
        public void LearningPathAsset_VictoryDescribesWhatWasActuallyCompleted()
        {
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(
                "Assets/PrograMago/Content/LearningPath.asset", assetType);
            var path = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);

            foreach (BattleDefinition battle in path.Battles)
            {
                if (battle.CompletionMode == BattleCompletionMode.OnCodeValidated)
                    Assert.That(battle.Victory.Title, Does.Not.Contain("batalha").IgnoreCase,
                        battle.Id + " termina por validação de código, sem combate.");
                Assert.That(battle.Victory.Achievement, Does.Not.StartWith("Você aplicou o conceito:"),
                    battle.Id + " deve explicar a conquista concreta.");
            }
            BattleDefinition inheritance = path.Battles.Single(b => b.Criterion == ValidationCriterion.ExtendMago);
            Assert.That(inheritance.Victory.Title, Does.Not.Contain("Poder elemental desbloqueado"),
                "A declaração da subclasse ainda não libera a escolha de formas.");
        }

        [Test]
        public void GrimoireAuthoringRefresh_PreservesReviewedVictoryMessages()
        {
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(
                "Assets/PrograMago/Content/LearningPath.asset", assetType);
            string original = EditorJsonUtility.ToJson(asset);
            bool wasDirty = EditorUtility.IsDirty(asset);
            var before = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);
            Type authoring = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.Editor.TCC48GrimoireContent"))
                .Single(type => type != null);
            try
            {
                authoring.GetMethod("Apply").Invoke(null, null);
                var after = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);
                Assert.That(after.Battles.Select(b => b.Victory.Title),
                    Is.EqualTo(before.Battles.Select(b => b.Victory.Title)));
                Assert.That(after.Battles.Select(b => b.Victory.Achievement),
                    Is.EqualTo(before.Battles.Select(b => b.Victory.Achievement)));
                Assert.That(after.Battles.Select(b => b.Victory.Review),
                    Is.EqualTo(before.Battles.Select(b => b.Victory.Review)));
            }
            finally
            {
                EditorJsonUtility.FromJsonOverwrite(original, asset);
                if (!wasDirty) EditorUtility.ClearDirty(asset);
            }
        }

        [Test]
        public void LearningPathAsset_PhaseOneContentUsesFiveIntegerAttributes()
        {
            const string assetPath = "Assets/PrograMago/Content/LearningPath.asset";
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(assetPath, assetType);
            var path = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);
            BattleDefinition attributeBattle = path.Battles[1];
            BattleDefinition constructionBattle = path.Battles[2];
            string attributeGuidance = string.Join(" ", attributeBattle.Hints);
            string constructionGuidance = string.Join(" ", constructionBattle.Hints);

            Assert.That(attributeBattle.Lesson.Task, Does.Contain("vida"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("dano"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("alcance"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("iniciativa"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("velocidadeAtaque"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("privado"));
            Assert.That(attributeBattle.Lesson.Task, Does.Contain("int"));
            Assert.That(attributeGuidance, Does.Not.Contain("private int iniciativa;"));
            Assert.That(attributeGuidance, Does.Not.Contain("private int velocidadeAtaque;"));
            Assert.That(attributeGuidance, Does.Not.Contain("float"));
            Assert.That(constructionBattle.Lesson.GameEffect, Does.Contain("25"));
            Assert.That(constructionBattle.Lesson.Task, Does.Contain("instância"));
            Assert.That(constructionGuidance, Does.Contain("argumentos"));
        }

        [Test]
        public void LearningPathAsset_EnemyLessonExplainsRequiredClassAndTrainingDummy()
        {
            const string assetPath = "Assets/PrograMago/Content/LearningPath.asset";
            Type assetType = AppDomain.CurrentDomain.GetAssemblies()
                .Select(assembly => assembly.GetType("PrograMago.UnityIntegration.LearningPathAsset"))
                .Single(type => type != null);
            UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath(assetPath, assetType);
            var path = (LearningPath)assetType.GetMethod("ToDomain").Invoke(asset, null);
            BattleDefinition enemyBattle = path.Battles[4];
            string guidance = string.Join(" ", enemyBattle.Hints);

            Assert.That(enemyBattle.Lesson.Task, Does.Contain("getElemento"));
            Assert.That(enemyBattle.Lesson.Task, Does.Contain("Boneco de Treinamento"));
            Assert.That(enemyBattle.Lesson.Task, Does.Contain("10"));
            Assert.That(enemyBattle.Lesson.Task, Does.Contain("neutro"));
            Assert.That(enemyBattle.Lesson.UsageExample, Does.Contain("getTitulo"));
            Assert.That(guidance, Does.Contain("devolve"));
            Assert.That(string.Join(" ", enemyBattle.Hints.Take(3)), Does.Not.Contain("public String getElemento()"),
                "As três primeiras dicas orientam sem mostrar o exemplo.");
            Assert.That(enemyBattle.Hints[3], Does.StartWith("Exemplo parcial:")
                .And.Contain("public String getElemento()")
                .And.Not.Contain("public class Inimigo"), "A quarta dica mostra apenas uma parte da solução.");
        }

        [Test]
        public void TutorialPanel_PersistsAllPedagogicalTextAreas()
        {
            GameObject panel = FindSceneObject("TutorialPanel");
            string[] textNames =
            {
                "BattleProgressText",
                "Title",
                "LessonText",
                "ObjectiveText",
                "HintText",
                "FeedbackText"
            };

            foreach (string textName in textNames)
            {
                GameObject textObject = FindSceneObject(textName);
                Assert.That(textObject.transform.parent, Is.SameAs(panel.transform));
                Assert.That(ReadBool(textObject, "m_RaycastTarget"), Is.False);
                AssertContainedByPanel(textObject, panel);
            }
        }

        [Test]
        public void VictoryOverlay_UsesFullScreenTranslucentBlackBackdropAndOpaqueCard()
        {
            GameObject canvas = FindSceneObject("Canvas");
            GameObject overlay = FindSceneObject("VictoryOverlay");
            GameObject card = FindSceneObject("VictoryCard");

            Assert.That(overlay.activeSelf, Is.False);
            Assert.That(card.activeSelf, Is.True);
            Assert.That(overlay.transform.parent, Is.SameAs(canvas.transform));
            AssertRectAnchors(overlay, Vector2.zero, Vector2.one);
            Color backdrop = ReadColor(overlay);
            Assert.That(backdrop.r, Is.Zero.Within(0.001f));
            Assert.That(backdrop.g, Is.Zero.Within(0.001f));
            Assert.That(backdrop.b, Is.Zero.Within(0.001f));
            Assert.That(backdrop.a, Is.InRange(0.55f, 0.8f));
            Assert.That(ReadBool(overlay, "m_RaycastTarget"), Is.True);

            Assert.That(card.transform.parent, Is.SameAs(overlay.transform));
            Assert.That(ReadColor(card).a, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void VictoryOverlay_PersistsReviewTextsAndAdvanceButton()
        {
            GameObject card = FindSceneObject("VictoryCard");
            GameObject title = FindSceneObject("VictoryTitleText");
            GameObject achievement = FindSceneObject("VictoryAchievementText");
            GameObject review = FindSceneObject("VictoryReviewText");
            GameObject button = FindSceneObject("NextBattleButton");

            Assert.That(title.transform.parent, Is.SameAs(card.transform));
            Assert.That(achievement.transform.parent, Is.SameAs(card.transform));
            Assert.That(review.transform.parent, Is.SameAs(card.transform));
            Assert.That(button.transform.parent, Is.SameAs(card.transform));
            Assert.That(ReadString(FindSceneObject("NextBattleButtonLabel"), "m_text"),
                Is.EqualTo("Próxima batalha"));
        }

        [Test]
        public void RestartProgressPanel_IsInitiallyHiddenAndUsesFiveSecondMessage()
        {
            GameObject panel = FindSceneObject("RestartProgressPanel");
            GameObject text = FindSceneObject("RestartProgressText");

            Assert.That(panel.activeSelf, Is.False);
            Assert.That(text.transform.parent, Is.SameAs(panel.transform));
            Assert.That(ReadString(text, "m_text"), Does.Contain("R"));
            Assert.That(ReadString(text, "m_text"), Does.Contain("5"));
        }

        [Test]
        public void Scene_PersistsLearningFlowBootstrapReferences()
        {
            MonoBehaviour bootstrapper = FindBehaviourWithProperty("learningPath");
            var serialized = new SerializedObject(bootstrapper);
            var expectedReferences = new System.Collections.Generic.Dictionary<string, string>
            {
                { "battleProgressText", "BattleProgressText" },
                { "titleText", "Title" },
                { "lessonText", "LessonText" },
                { "objectiveText", "ObjectiveText" },
                { "hintText", "HintText" },
                { "victoryOverlay", "VictoryOverlay" },
                { "victoryTitleText", "VictoryTitleText" },
                { "victoryAchievementText", "VictoryAchievementText" },
                { "victoryReviewText", "VictoryReviewText" },
                { "nextBattleButton", "NextBattleButton" },
                { "restartProgressPanel", "RestartProgressPanel" },
                { "restartProgressText", "RestartProgressText" }
            };

            UnityEngine.Object pathAsset = serialized.FindProperty("learningPath").objectReferenceValue;
            Assert.That(pathAsset, Is.Not.Null);
            Assert.That(
                AssetDatabase.GetAssetPath(pathAsset),
                Is.EqualTo("Assets/PrograMago/Content/LearningPath.asset"));

            foreach (var expected in expectedReferences)
            {
                SerializedProperty property = serialized.FindProperty(expected.Key);
                Assert.That(property, Is.Not.Null, $"Referência {expected.Key} ausente.");
                Assert.That(property.objectReferenceValue, Is.Not.Null, $"Referência {expected.Key} não atribuída.");
                if (property.objectReferenceValue is Component component)
                {
                    Assert.That(component.gameObject.name, Is.EqualTo(expected.Value));
                }
                else if (property.objectReferenceValue is GameObject gameObject)
                {
                    Assert.That(gameObject.name, Is.EqualTo(expected.Value));
                }
            }
        }

        private GameObject FindSceneObject(string objectName)
        {
            GameObject sceneObject = FindSceneObjectOrNull(objectName);
            Assert.That(sceneObject, Is.Not.Null, $"Objeto {objectName} não encontrado na cena.");
            return sceneObject;
        }

        private GameObject FindSceneObjectOrNull(string objectName)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Where(candidate => candidate.name == objectName)
                .Select(candidate => candidate.gameObject)
                .SingleOrDefault();
        }

        private MonoBehaviour FindBehaviourWithProperty(string propertyName)
        {
            MonoBehaviour behaviour = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .SingleOrDefault(candidate => HasProperty(candidate, propertyName));
            Assert.That(behaviour, Is.Not.Null, $"Componente com {propertyName} não encontrado.");
            return behaviour;
        }

        private static MonoBehaviour FindBehaviourWithProperty(GameObject sceneObject, string propertyName)
        {
            MonoBehaviour behaviour = sceneObject.GetComponents<MonoBehaviour>()
                .SingleOrDefault(candidate => HasProperty(candidate, propertyName));
            Assert.That(
                behaviour,
                Is.Not.Null,
                $"{sceneObject.name} não possui componente com {propertyName}.");
            return behaviour;
        }

        private static bool HasProperty(MonoBehaviour behaviour, string propertyName)
        {
            return behaviour != null && new SerializedObject(behaviour).FindProperty(propertyName) != null;
        }

        private static string ReadString(GameObject sceneObject, string propertyName)
        {
            MonoBehaviour behaviour = FindBehaviourWithProperty(sceneObject, propertyName);
            return new SerializedObject(behaviour).FindProperty(propertyName).stringValue;
        }

        private static bool ReadBool(GameObject sceneObject, string propertyName)
        {
            MonoBehaviour behaviour = FindBehaviourWithProperty(sceneObject, propertyName);
            return new SerializedObject(behaviour).FindProperty(propertyName).boolValue;
        }

        private static Color ReadColor(GameObject sceneObject)
        {
            MonoBehaviour behaviour = FindBehaviourWithProperty(sceneObject, "m_Color");
            return new SerializedObject(behaviour).FindProperty("m_Color").colorValue;
        }

        private static void AssertContainedByPanel(GameObject child, GameObject panel)
        {
            var childCorners = new Vector3[4];
            var panelCorners = new Vector3[4];
            child.GetComponent<RectTransform>().GetWorldCorners(childCorners);
            panel.GetComponent<RectTransform>().GetWorldCorners(panelCorners);

            const float tolerance = 0.01f;
            foreach (Vector3 corner in childCorners)
            {
                Assert.That(corner.x, Is.InRange(panelCorners[0].x - tolerance, panelCorners[2].x + tolerance));
                Assert.That(corner.y, Is.InRange(panelCorners[0].y - tolerance, panelCorners[2].y + tolerance));
            }
        }

        private static void AssertRectAnchors(GameObject sceneObject, Vector2 expectedMin, Vector2 expectedMax)
        {
            RectTransform rect = sceneObject.GetComponent<RectTransform>();
            Assert.That(rect, Is.Not.Null, $"{sceneObject.name} deve possuir RectTransform.");
            Assert.That(rect.anchorMin.x, Is.EqualTo(expectedMin.x).Within(0.001f));
            Assert.That(rect.anchorMin.y, Is.EqualTo(expectedMin.y).Within(0.001f));
            Assert.That(rect.anchorMax.x, Is.EqualTo(expectedMax.x).Within(0.001f));
            Assert.That(rect.anchorMax.y, Is.EqualTo(expectedMax.y).Within(0.001f));
        }

        private static Rect WorldRect(GameObject sceneObject)
        {
            var corners = new Vector3[4];
            sceneObject.GetComponent<RectTransform>().GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }
    }
}
