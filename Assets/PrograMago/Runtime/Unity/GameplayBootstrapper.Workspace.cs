using PrograMago.Application;
using PrograMago.Domain;
using PrograMago.Language;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        private const float DefinitionStripWidth = 796f;
        private const float CombatActionStripStartX = 808f;
        private const float TimelineContentWidth = 992f;
        private const float TimelineHeight = 84f;
        private const float TimelineButtonHeight = 48f;
        private const float TimelineButtonBottom = 8f;
        private static readonly float[] CodeFileButtonWidths = { 160f, 184f, 216f };

        private void EnsureWorkspaceControls()
        {
            if (definitionStrip == null || editorPanel == null) return;
            LayoutCodeFileButtons();
            EnsureWorkspaceTitles();
            preparationWorkspaceButton = FindOrCreateWorkspaceButton(preparationWorkspaceButton,
                "PreparationWorkspaceButton", "Ajustes", 624f);
            approveMethodButton = FindOrCreateWorkspaceButton(approveMethodButton,
                "ApproveMethodButton", "Aprovar método", 0f);
            if (methodsWorkspaceButton != null)
            {
                LayoutWorkspaceButton(methodsWorkspaceButton, 624f, 160f);
                methodsWorkspaceButton.onClick.RemoveAllListeners();
                methodsWorkspaceButton.gameObject.SetActive(false);
            }
            preparationWorkspaceButton.onClick.RemoveAllListeners();
            preparationWorkspaceButton.onClick.AddListener(() => SelectWorkspace(WorkspaceArea.Preparation));
            if (approveMethodButton != null)
            {
                approveMethodButton.onClick.RemoveAllListeners();
                approveMethodButton.gameObject.SetActive(false);
            }
            LayoutWorkspaceButton(preparationWorkspaceButton, 624f, 160f);
            RefreshCodeBlockButtons();
            UpdateWorkspaceUi();
        }

        private void BindWorkspaceControls()
        {
            preparationWorkspaceButton.onClick.AddListener(() => SelectWorkspace(WorkspaceArea.Preparation));
            if (methodsWorkspaceButton != null) methodsWorkspaceButton.gameObject.SetActive(false);
            if (approveMethodButton != null) approveMethodButton.gameObject.SetActive(false);
            RefreshCodeBlockButtons();
            UpdateWorkspaceUi();
        }

        private void LayoutCodeFileButtons()
        {
            float x = 16f;
            for (int index = 0; index < codeBlockButtons.Length; index++)
            {
                if (codeBlockButtons[index] == null) continue;
                RectTransform rect = codeBlockButtons[index].GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
                rect.anchoredPosition = new Vector2(x, TimelineButtonBottom);
                rect.sizeDelta = new Vector2(CodeFileButtonWidths[index], TimelineButtonHeight);
                TMP_Text label = codeBlockButtons[index].GetComponentInChildren<TMP_Text>();
                label.rectTransform.anchorMin = new Vector2(.06f,.12f);
                label.rectTransform.anchorMax = new Vector2(.94f,.88f);
                label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
                label.fontSizeMin = 15; label.fontSizeMax = 16;
                x += CodeFileButtonWidths[index] + 12f;
            }
        }

        private void EnsureWorkspaceTitles()
        {
            Transform legacyTitle = definitionStrip.Find("DefinitionBlocksTitle");
            if (legacyTitle != null) legacyTitle.gameObject.SetActive(false);
            LayoutWorkspaceTitle("PhaseCodeGroupTitle", "BLOCOS DE CÓDIGO", 16f, 584f);
            LayoutWorkspaceTitle("WizardConfigGroupTitle", "AJUSTES", 624f, 160f);
        }

        private void LayoutWorkspaceTitle(string name, string text, float x, float width)
        {
            Transform existing = definitionStrip.Find(name);
            TMP_Text label = existing == null
                ? CreateLabel(name, definitionStrip, text, Vector2.zero, Vector2.zero)
                : existing.GetComponent<TMP_Text>();
            label.text = text;
            label.color = new Color32(218, 219, 231, 255);
            label.fontStyle = FontStyles.Bold;
            label.fontSizeMin = 12f;
            label.fontSizeMax = 14f;
            label.alignment = TextAlignmentOptions.BottomLeft;
            label.raycastTarget = false;
            RectTransform rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(x + 4f, 64f);
            rect.sizeDelta = new Vector2(width - 8f, 16f);
        }

        private Button FindOrCreateWorkspaceButton(Button current, string name, string label, float x)
        {
            if (current == null)
            {
                GameObject existing = GameObject.Find(name);
                if (existing != null) current = existing.GetComponent<Button>();
            }
            if (current == null)
            {
                current = CreateArrow(name, definitionStrip, label, x, 100f);
                current.gameObject.name = name;
            }
            TMP_Text text = current.GetComponentInChildren<TMP_Text>();
            if (text != null) text.text = label;
            return current;
        }

        private void LayoutWorkspaceButton(Button button, float x, float width)
        {
            if (button == null) return;
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(x, TimelineButtonBottom);
            rect.sizeDelta = new Vector2(width, TimelineButtonHeight);
        }

        private void SelectWorkspace(WorkspaceArea area)
        {
            StoreWorkspaceText();
            selectedCombatBlock = -1;
            workspaceArea = area;
            if (area == WorkspaceArea.Classes)
            {
                codeBlocks.Select(codeBlocks.ActiveIndex);
                ShowCodeDocument(codeBlocks.ActiveText);
            }
            else if (area == WorkspaceArea.Preparation)
            {
                ShowCodeDocument(preparationCode);
                feedbackText.text = $"Ajustes: {(declaredMago == null ? "mago" : declaredMago.InstanceName)}.setAlcance(5);\n" +
                    "Uma chamada por linha. Valores de 1 a 15, soma até 25. Batalhar aplica. Consulte a página 4 do grimório.";
            }
            UpdateWorkspaceUi();
            RefreshCodeBlockButtons();
            RefreshCombatActionButtons();
        }

        private void StoreWorkspaceText()
        {
            if (codeInput == null) return;
            if (workspaceArea == WorkspaceArea.Classes || workspaceArea == WorkspaceArea.Strategy)
            {
                if (workspaceArea == WorkspaceArea.Classes && selectedCombatBlock >= 0 && selectedCombatBlock < combatCodeBlocks.Count)
                    combatCodeBlocks[selectedCombatBlock] = codeInput.text;
                else
                    codeBlocks.SetActiveText(codeInput.text);
            }
            else if (workspaceArea == WorkspaceArea.Methods)
            {
                methodDraft = codeInput.text;
            }
            else
            {
                preparationCode = codeInput.text;
            }
        }

        private void ApproveMethod()
        {
            if (workspaceArea != WorkspaceArea.Methods || combat != null) return;
            StoreWorkspaceText();
            if (!magoMethodBook.TryApprove(methodDraft, out string error))
            {
                feedbackText.color = new Color32(156, 39, 49, 255);
                feedbackText.text = error;
                return;
            }
            methodDraft = string.Empty;
            codeInput.SetTextWithoutNotify(string.Empty);
            feedbackText.color = new Color32(40, 82, 100, 255);
            feedbackText.text = $"Método aprovado ({magoMethodBook.ApprovedSources.Count}/{MagoMethodBook.Names.Length}).";
            UpdateWorkspaceUi();
            SaveProgress();
        }

        private bool TryApplyPreparation()
        {
            StoreWorkspaceText();
            if (declaredMago == null)
            {
                feedbackText.color = new Color32(156, 39, 49, 255);
                feedbackText.text = "Conclua a classe e a instância do Mago antes da preparação.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(preparationCode))
            {
                preparedMago = null;
                CurrentMago = declaredMago;
                RenderWizard();
                return true;
            }
            ValidationCriterion currentCriterion = learningFlowPresenter.Progress.CurrentBattle.Criterion;
            ValidationCriterion preparationCriterion = currentCriterion == ValidationCriterion.DefineAndCallSpellMethod ||
                currentCriterion == ValidationCriterion.ExtendMago || currentCriterion == ValidationCriterion.OverrideSpellWithSuper ||
                currentCriterion == ValidationCriterion.UsePolymorphicMagoReference
                ? currentCriterion : ValidationCriterion.AddMagoSetters;
            string setterSource = preparationCriterion == ValidationCriterion.AddMagoSetters
                ? codeBlocks.Snapshot()[0] : SourceCode;
            TokenizationResult setterTokens = new CodeTokenizer().Tokenize(setterSource);
            if (!setterTokens.IsSuccess)
            {
                feedbackText.color = new Color32(156, 39, 49, 255);
                feedbackText.text = "Não foi possível ler a classe Mago para conferir os setters.";
                return false;
            }
            var setterExercise = new ExerciseDefinition("mago-setters", "Mago", "Valide os setters do Mago.");
            ExerciseValidationResult setters = new ExerciseCodeValidator().Validate(
                setterTokens.Tokens, setterExercise, preparationCriterion);
            if (!setters.IsSuccess)
            {
                feedbackText.color = new Color32(156, 39, 49, 255);
                feedbackText.text = "Ajustes indisponíveis: " + setters.Diagnostic.Detail;
                return false;
            }
            var learnedSetters = new MagoMethodBook(new[]
            {
                MagoMethodBook.Examples[0], MagoMethodBook.Examples[1], MagoMethodBook.Examples[2],
                MagoMethodBook.Examples[3], MagoMethodBook.Examples[4]
            });
            PreparationResult result = MagoPreparation.Evaluate(declaredMago, learnedSetters, preparationCode);
            if (!result.IsSuccess)
            {
                feedbackText.color = new Color32(156, 39, 49, 255);
                feedbackText.text = "Preparação inválida: " + result.Error;
                return false;
            }
            preparedMago = result.Mago;
            CurrentMago = preparedMago;
            RenderWizard();
            return true;
        }

        private void UpdateWorkspaceUi()
        {
            if (codeInput == null) return;
            bool editing = combat == null && interactionEnabled;
            bool classesEditable = workspaceArea == WorkspaceArea.Classes && selectedCombatBlock >= 0 ||
                workspaceArea == WorkspaceArea.Classes && IsCodeBlockEditable(codeBlocks.ActiveIndex);
            codeInput.interactable = editing && (workspaceArea == WorkspaceArea.Preparation || classesEditable ||
                workspaceArea == WorkspaceArea.Strategy && IsCodeBlockEditable(2));
            for (int index = 0; index < codeBlockButtons.Length; index++)
                if (codeBlockButtons[index] != null)
                    codeBlockButtons[index].interactable = editing && IsCodeBlockEditable(index);
            bool adjustmentsAvailable = learningFlowPresenter != null &&
                learningFlowPresenter.Progress.CurrentBattleIndex >= 4;
            if (preparationWorkspaceButton != null)
                preparationWorkspaceButton.interactable = editing && adjustmentsAvailable;
            if (approveMethodButton != null)
            {
                approveMethodButton.gameObject.SetActive(false);
                approveMethodButton.interactable = false;
            }
            if (preparationWorkspaceButton != null)
                SetWorkspaceButtonSelection(preparationWorkspaceButton, workspaceArea == WorkspaceArea.Preparation);
        }

        private void ShowCodeDocument(string source)
        {
            validationFeedback?.Cancel();
            if (codeInput == null) return;
            if (!UnityEngine.Application.isPlaying)
            {
                codeInput.SetTextWithoutNotify(source ?? string.Empty);
                codeInput.ForceLabelUpdate();
                return;
            }
            var session = codeInput.GetComponent<CodeEditorSession>();
            if (session == null) session = codeInput.gameObject.AddComponent<CodeEditorSession>();
            string key = workspaceArea == WorkspaceArea.Classes || workspaceArea == WorkspaceArea.Strategy
                ? selectedCombatBlock >= 0 ? "combat:" + selectedCombatBlock : "block:" + codeBlocks.ActiveIndex
                : workspaceArea.ToString();
            session.LoadDocument(key, source);
        }

        private static void SetWorkspaceButtonSelection(UnityEngine.UI.Button button, bool selected)
        {
            if (button == null || button.targetGraphic == null) return;
            Color normal = selected ? new Color32(48, 143, 149, 255) : new Color32(105, 77, 47, 255);
            var colors = button.colors;
            colors.normalColor = colors.selectedColor = normal;
            colors.highlightedColor = Color.Lerp(normal, Color.white, .15f);
            colors.pressedColor = Color.Lerp(normal, Color.black, .2f);
            colors.disabledColor = selected ? new Color32(48, 112, 118, 255) : new Color32(102, 97, 79, 255);
            button.targetGraphic.color = Color.white;
            button.colors = colors;
        }

        private void FocusEditableDefinitionBlock(int index)
        {
            if (codeInput == null || index < 0 || index >= codeBlockButtons.Length ||
                !IsCodeBlockEditable(index)) return;

            StoreWorkspaceText();
            workspaceArea = WorkspaceArea.Classes;
            selectedCombatBlock = -1;
            codeBlocks.Select(index);
            ShowCodeDocument(codeBlocks.ActiveText);
            RefreshCodeBlockButtons();
        }

        private bool IsCodeBlockEditable(int index)
        {
            return index >= 0 && index < CodeBlockDocument.BlockCount;
        }

        private void ResetWorkspace()
        {
            magoMethodBook = new MagoMethodBook();
            methodDraft = string.Empty;
            preparationCode = string.Empty;
            declaredMago = null;
            preparedMago = null;
            interactionEnabled = true;
            workspaceArea = WorkspaceArea.Classes;
        }
    }
}
