using TMPro;
using UnityEngine;

namespace PrograMago.UnityIntegration
{
    public sealed partial class GameplayBootstrapper
    {
        private Vector2 sidebarSize;
        private string sidebarTask, sidebarTitle;
        private TMP_FontAsset sidebarFont;

        private void LayoutLearningSidebar()
        {
            if (openGrimoireButton == null) return;
            var parent = openGrimoireButton.transform.parent as RectTransform;
            if (parent == null || parent.rect.height <= 0) return;
            if (sidebarSize == parent.rect.size && sidebarTask == objectiveText.text &&
                sidebarTitle == titleText.text && sidebarFont == objectiveText.font) return;
            sidebarSize = parent.rect.size; sidebarTask = objectiveText.text;
            sidebarTitle = titleText.text; sidebarFont = objectiveText.font;
            float height = parent.rect.height, width = parent.rect.width * .88f;
            SidebarRegion(battleProgressText.rectTransform,.06f,.83f,height-42,height-12);
            titleText.enableAutoSizing = false; titleText.fontSize = 24;
            float titleHeight = Mathf.Clamp(titleText.GetPreferredValues(titleText.text,width,999).y+8,32,76);
            float titleTop = height-54;
            SidebarRegion(titleText.rectTransform,.06f,.94f,titleTop-titleHeight,titleTop);
            titleText.enableAutoSizing = true; titleText.fontSizeMin = 20; titleText.fontSizeMax = 24;
            float errorHeight = Mathf.Clamp(height*.17f,112,128), errorTop = 16+errorHeight;
            SidebarRegion(feedbackText.rectTransform,.06f,.94f,16,errorTop);
            feedbackText.enableAutoSizing = true; feedbackText.fontSizeMin = 18; feedbackText.fontSizeMax = 20;
            float taskTop = titleTop-titleHeight-12;
            objectiveText.enableAutoSizing = false; objectiveText.fontSize = 18;
            float taskHeight = Mathf.Min(objectiveText.GetPreferredValues(objectiveText.text,width,999).y+8,
                Mathf.Max(60,taskTop-errorTop-154));
            SidebarRegion(objectiveText.rectTransform,.06f,.94f,taskTop-taskHeight,taskTop);
            objectiveText.enableAutoSizing = true; objectiveText.fontSizeMin = 16; objectiveText.fontSizeMax = 18;
            float bookBottom = errorTop+12, bookTop = taskTop-taskHeight-12;
            var button = openGrimoireButton.GetComponent<RectTransform>();
            SidebarRegion(button,.10f,.90f,bookBottom,bookTop);
            float iconSize = Mathf.Max(20,Mathf.Min(button.rect.width*.92f,(bookTop-bookBottom-48)/1.22f));
            Vector2 center = new Vector2(0,48+iconSize*.61f);
            var icon = button.Find("GrimoireBookIcon") as RectTransform;
            if(icon != null) {
                icon.anchorMin = icon.anchorMax = new Vector2(.5f,0); icon.pivot = new Vector2(.5f,.5f);
                icon.sizeDelta = new Vector2(iconSize,iconSize); icon.anchoredPosition = center;
                icon.GetComponent<GrimoireBookIdle>()?.SetRestingPosition(center);
            }
            var orbit = button.Find("GrimoireMagicCircle") as RectTransform;
            if(orbit != null) {
                orbit.anchorMin = orbit.anchorMax = new Vector2(.5f,0); orbit.pivot = new Vector2(.5f,.5f);
                orbit.sizeDelta = new Vector2(iconSize*1.16f,iconSize*1.16f); orbit.anchoredPosition = center;
            }
            TMP_Text label = openGrimoireButton.GetComponentInChildren<TMP_Text>();
            SidebarRegion(label.rectTransform,0,1,0,42);
            label.enableAutoSizing = true; label.fontSizeMin = 18; label.fontSizeMax = 22;
        }

        private static void SidebarRegion(RectTransform rect, float left, float right, float bottom, float top)
        {
            rect.anchorMin = new Vector2(left,0); rect.anchorMax = new Vector2(right,0);
            rect.pivot = new Vector2(.5f,0);
            rect.offsetMin = new Vector2(0,bottom); rect.offsetMax = new Vector2(0,top);
        }
    }
}
