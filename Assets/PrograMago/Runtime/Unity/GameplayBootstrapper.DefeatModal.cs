using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        private TMP_Text defeatBodyText;
        private bool HasLostAttempt => attemptLife == 0 || combat != null &&
            (combat.WizardLife <= 0 || combat.Outcome == Domain.CombatOutcome.Defeat);

        private void EnsureDefeatModal()
        {
            if (combatDefeatOverlay == null || retryCombatButton == null) return;
            var root = combatDefeatOverlay.GetComponent<RectTransform>();
            var canvas = arenaFrame.GetComponentInParent<Canvas>().rootCanvas;
            root.SetParent(canvas.transform, false);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = root.offsetMax = Vector2.zero;
            root.SetAsLastSibling();
            var shade = root.GetComponent<UnityEngine.UI.Image>();
            shade.sprite = null;
            shade.type = UnityEngine.UI.Image.Type.Simple;
            shade.color = new Color32(21, 17, 28, 184);
            shade.raycastTarget = true;
            Transform legacyBorder = root.Find("PaperBorder");
            if (legacyBorder != null) legacyBorder.gameObject.SetActive(false);

            Transform existing = root.Find("CombatDefeatCard");
            RectTransform card = existing == null
                ? CreatePanel("CombatDefeatCard", root, Vector2.one * .5f, Vector2.one * .5f, Color.white)
                : existing.GetComponent<RectTransform>();
            card.anchorMin = card.anchorMax = card.pivot = Vector2.one * .5f;
            card.anchoredPosition = Vector2.zero;
            card.sizeDelta = new Vector2(Mathf.Min(600, canvas.GetComponent<RectTransform>().rect.width - 48), 360);
            ApplyPaperPanel(card.GetComponent<UnityEngine.UI.Image>(), new Color32(231, 216, 177, 255));
            card.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;

            var title = card.Find("CombatDefeatTitle") ?? root.Find("CombatDefeatTitle");
            title.SetParent(card, false);
            var heading = title.GetComponent<TMP_Text>();
            heading.text = "Seu mago caiu";
            LayoutDefeatText(heading, new Vector2(.08f, .73f), new Vector2(.92f, .92f), 34,
                new Color32(133, 47, 54, 255));
            heading.fontStyle = FontStyles.Bold;
            Transform body = card.Find("CombatDefeatBody");
            defeatBodyText = body == null ? CreateLabel("CombatDefeatBody", card, "", Vector2.zero, Vector2.one)
                : body.GetComponent<TMP_Text>();
            defeatBodyText.text = "Você ficou sem vida nesta batalha.\nTente novamente com a vida completa.\nSeu código foi mantido.";
            LayoutDefeatText(defeatBodyText, new Vector2(.08f, .42f), new Vector2(.92f, .70f), 24,
                new Color32(72, 52, 34, 255));

            retryCombatButton.transform.SetParent(card, false);
            LayoutDefeatButton(retryCombatButton, new Vector2(.10f, .23f), new Vector2(.90f, .40f), true);
            Transform map = card.Find("DefeatMapButton");
            var mapButton = map == null ? CreateButton("DefeatMapButton", card, "Mapa [M]", Vector2.zero, Vector2.one)
                : map.GetComponent<UnityEngine.UI.Button>();
            LayoutDefeatButton(mapButton, new Vector2(.10f, .06f), new Vector2(.90f, .20f), false);
        }

        private static void LayoutDefeatText(TMP_Text text, Vector2 min, Vector2 max, float size, Color color)
        {
            var rect = text.rectTransform;
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            text.enableAutoSizing = false;
            text.fontSize = size;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.alignment = TextAlignmentOptions.Center;
            text.margin = Vector4.zero;
            text.color = color;
            text.raycastTarget = false;
        }

        private void LayoutDefeatButton(UnityEngine.UI.Button button, Vector2 min, Vector2 max, bool primary)
        {
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            ApplyButtonArt(button, primary);
            SetWorkspaceButtonSelection(button, primary);
            var label = button.GetComponentInChildren<TMP_Text>();
            LayoutDefeatText(label, new Vector2(.03f, 0), new Vector2(.97f, 1), 24, Color.white);
            label.fontStyle = FontStyles.Bold;
        }

        private void ShowDefeatModal(bool codeErrors = false)
        {
            if (defeatBodyText != null)
                defeatBodyText.text = codeErrors
                    ? "Os erros esgotaram sua vida.\nTente novamente para corrigir o código.\nSeu código foi mantido."
                    : "Você ficou sem vida nesta batalha.\nTente novamente com a vida completa.\nSeu código foi mantido.";
            codeInput.DeactivateInputField();
            combatDefeatOverlay.transform.SetAsLastSibling();
            combatDefeatOverlay.SetActive(true);
            pauseCombatButton.gameObject.SetActive(false);
            SetInteractionEnabled(false);
        }
    }
}
