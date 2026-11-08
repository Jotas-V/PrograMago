using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
#if UNITY_EDITOR
        private void PrepareSidebarLayout()
        {
            var parent = openGrimoireButton.transform.parent as RectTransform;
            var layout = parent.GetComponent<UnityEngine.UI.VerticalLayoutGroup>();
            if (layout == null) layout = parent.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.padding = new RectOffset(29,29,12,16); layout.spacing = 12;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true; layout.childForceExpandHeight = false;
            foreach (Transform child in parent) {
                var element = child.GetComponent<UnityEngine.UI.LayoutElement>();
                if (element == null) element = child.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
                element.ignoreLayout = child != battleProgressText.transform && child != titleText.transform &&
                    child != objectiveText.transform && child != openGrimoireButton.transform && child != feedbackText.transform;
            }
            TMP_Text[] texts = { battleProgressText, titleText, objectiveText, feedbackText };
            float[] sizes = { 18,24,18,20 };
            for (int i=0;i<texts.Length;i++) {
                texts[i].enableAutoSizing = false; texts[i].fontSize = sizes[i];
                var element = texts[i].GetComponent<UnityEngine.UI.LayoutElement>();
                element.minHeight = -1; element.preferredHeight = -1; element.flexibleHeight = 0;
                texts[i].rectTransform.localScale = Vector3.one;
            }
            battleProgressText.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = 30;
            feedbackText.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = 128;
            var button = openGrimoireButton.GetComponent<RectTransform>();
            var bookLayout = button.GetComponent<UnityEngine.UI.LayoutElement>();
            bookLayout.minHeight = 154; bookLayout.preferredHeight = 154; bookLayout.flexibleHeight = 1;
            battleProgressText.transform.SetAsFirstSibling();
            titleText.transform.SetSiblingIndex(1); objectiveText.transform.SetSiblingIndex(2);
            button.SetSiblingIndex(3); feedbackText.transform.SetSiblingIndex(4);
            foreach (string name in new[] { "GrimoireBookIcon", "GrimoireMagicCircle" }) {
                var rect = button.Find(name) as RectTransform;
                rect.anchorMin = new Vector2(.04f,0); rect.anchorMax = new Vector2(.96f,1);
                rect.pivot = Vector2.one * .5f;
                rect.offsetMin = new Vector2(0,48); rect.offsetMax = new Vector2(0,-12);
                rect.localRotation = Quaternion.identity;
                rect.GetComponent<GrimoireBookIdle>()?.SetRestingPosition(rect.anchoredPosition);
            }
            var label = openGrimoireButton.GetComponentInChildren<TMP_Text>();
            label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = new Vector2(1,0);
            label.rectTransform.offsetMin = Vector2.zero; label.rectTransform.offsetMax = new Vector2(0,42);
            label.enableAutoSizing = true; label.fontSizeMin = 18; label.fontSizeMax = 22;
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
        }
#endif
    }
}
