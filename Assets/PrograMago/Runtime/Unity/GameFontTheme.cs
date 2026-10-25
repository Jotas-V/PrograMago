using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PrograMago.UnityIntegration
{
    public static class GameFontTheme
    {
        private static TMP_FontAsset font;

#if UNITY_EDITOR
        public static void PrepareScene(Scene scene)
        {
            font = Resources.Load<TMP_FontAsset>("Fonts/PixelCode SDF");
            if (font == null) return;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (text.font == font) continue;
                    text.font = font;
                    text.fontSharedMaterial = font.material;
                }
        }
#endif
    }
}
