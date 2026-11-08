using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        [SerializeField] private GameObject editorPreviewRoot;
        [SerializeField] private CodeValidationFeedback validationFeedback;
        private void HandleCodeValidated() => validationFeedback?.Play();
        [SerializeField] private Button addCombatBlockButton;
        [SerializeField] private Button removeCombatBlockButton;
        [SerializeField] private Button retryCombatButton;
        [SerializeField] private Button tutorialPreviousButton;
        [SerializeField] private Button tutorialNextButton;
        [SerializeField] private Button copyEnemyExampleButton;

        private bool BindScenePresentation()
        {
            if (editorPreviewRoot != null) editorPreviewRoot.SetActive(false);
            if (timelineContent == null || enemyGuide == null || magoStatsText == null ||
                enemyStatsText == null || combatDefeatOverlay == null || editorPanel == null ||
                pauseCombatButton == null || combatStatusText == null ||
                retryCombatButton == null ||
                tutorialPreviousButton == null || tutorialNextButton == null || copyEnemyExampleButton == null)
            {
                Debug.LogError("A apresentação da MainScene precisa ser preparada e salva no Editor.");
                return false;
            }

            editorAnchorMaxX = editorPanel.anchorMax.x;
            BindWorkspaceControls();
            magoStatsText.text = enemyStatsText.text = combatStatusText.text = string.Empty;
            combatStatusText.gameObject.SetActive(false);
            pauseCombatButton.gameObject.SetActive(false);
            combatDefeatOverlay.SetActive(false);
            DisableLegacyTimelineControls();
            for (int i = 0; i < codeBlockButtons.Length; i++)
            {
                int index = i;
                codeBlockButtons[i].onClick.AddListener(() => SelectCodeBlock(index));
                CombatActionDragHandle dragHandle = codeBlockButtons[i].GetComponent<CombatActionDragHandle>();
                if (dragHandle != null) dragHandle.enabled = false;
            }
            RebuildActionArrows();
            pauseCombatButton.onClick.AddListener(ToggleCombatPause);
            retryCombatButton.onClick.AddListener(RetryCombat);
            tutorialPreviousButton.onClick.AddListener(() => { tutorialStep = Mathf.Max(0, tutorialStep - 1); RenderTutorialStep(); });
            tutorialNextButton.onClick.AddListener(() => { tutorialStep = Mathf.Min(5, tutorialStep + 1); RenderTutorialStep(); });
            copyEnemyExampleButton.onClick.AddListener(() => {
                GUIUtility.systemCopyBuffer = EnemyTutorialExample;
                feedbackText.text = "Exemplo copiado. Cole em um bloco vazio; preserve o Mago.";
            });
            return true;
        }

#if UNITY_EDITOR
        // Explicit authoring operation: never loads a save or starts the game presenters.
        [ContextMenu("Preparar apresentação da cena")]
        public void PrepareScenePresentation()
        {
            if (UnityEngine.Application.isPlaying) return;
            if (timelineContent == null)
            {
                CreateMagoStatsText();
                CreateEnemyStatsText();
                CreateCodeBlockButtons();
                CreateCombatControls();
                CreateArenaPresentation();
                CreateEnemyGuide();
            }
            EnsureWorkspaceControls();
            PrepareLevelMapNavigation();
            PrepareIntroductionPresentation();
            LoadTCC40Visuals();
            ApplyTCC40PresentationArt();
            PrepareHealthBars();
            // The book deliberately overrides the generic button theme with a transparent hit area.
            PrepareGrimoirePresentation();
            EnsureDefeatModal();
            PrepareModalEntrance(victoryOverlay,"VictoryCard");
            PrepareModalEntrance(combatDefeatOverlay,"CombatDefeatCard");
            EnsureArenaAtmosphere();
            RestoreTimelineOrder(null);
            DisableLegacyTimelineControls();
            SetTimelineAvailable(true);
            ShowEnemyGuide(true);
            var path = learningPath.ToDomain();
            ShowBattle(path.Battles[0], 1, path.Battles.Count);
            magoStatsText.text = "Prévia do Mago · atributos definidos pelo código";
            enemyStatsText.text = "Prévia do Boneco · casa 16";
            combatStatusText.text = "Prévia do Editor · o progresso do jogador é carregado somente no Play";
            workspaceArea = WorkspaceArea.Classes;
            UpdateWorkspaceUi();
            feedbackText.text = string.Empty;
            PrepareSidebarLayout();
            PrepareValidationFeedback();
            combatStatusText.gameObject.SetActive(true);
            victoryOverlay.SetActive(false);
            restartProgressPanel.SetActive(false);
            UnityEngine.Canvas.ForceUpdateCanvases();
            UpdateArenaPresentation();
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }

        public void SetEditorPreview(GameObject root) { editorPreviewRoot = root; }

        private static void PrepareModalEntrance(GameObject root, string cardName)
        {
            var entrance = root.GetComponent<ModalEntrance>();
            if (entrance == null) entrance = root.AddComponent<ModalEntrance>();
            entrance.Prepare(root.transform.Find(cardName) as RectTransform);
        }

        private void PrepareValidationFeedback()
        {
            if (validationFeedback == null) {
                var existing = editorPanel.Find("CodeValidationFeedback");
                if (existing != null) validationFeedback = existing.GetComponent<CodeValidationFeedback>();
                else {
                    var item = new GameObject("CodeValidationFeedback",typeof(RectTransform),typeof(CanvasRenderer),typeof(CodeValidationFeedback));
                    item.transform.SetParent(editorPanel,false);
                    validationFeedback = item.GetComponent<CodeValidationFeedback>();
                }
            }
            var rect = validationFeedback.rectTransform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            rect.SetAsLastSibling();
            validationFeedback.Prepare(feedbackText);
        }

        public void RefreshEditorArena(GameObject wizard, GameObject enemy)
        {
            if (UnityEngine.Application.isPlaying) return;
            UpdateArenaPresentation();
            StandInCell(wizard, 0);
            StandInCell(enemy, Domain.CombatEngine.CellCount - 1);
        }
#endif

        private void DisableLegacyTimelineControls()
        {
            if (addCombatBlockButton != null)
            {
                addCombatBlockButton.onClick.RemoveAllListeners();
                addCombatBlockButton.interactable = false;
                addCombatBlockButton.gameObject.SetActive(false);
            }
            if (removeCombatBlockButton != null)
            {
                removeCombatBlockButton.onClick.RemoveAllListeners();
                removeCombatBlockButton.interactable = false;
                removeCombatBlockButton.gameObject.SetActive(false);
            }
        }
    }
}
