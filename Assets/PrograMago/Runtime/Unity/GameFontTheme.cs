using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PrograMago.UnityIntegration
{
    public static class GameFontTheme
    {
        private static TMP_FontAsset font;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            font = Resources.Load<TMP_FontAsset>("Fonts/PixelCode SDF");
            SceneManager.sceneLoaded -= ApplyScene;
            SceneManager.sceneLoaded += ApplyScene;
        }

        private static void ApplyScene(Scene scene, LoadSceneMode mode)
        {
            if (font == null) return;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (text.font == font) continue;
                    text.font = font;
                    text.fontSharedMaterial = font.material;
                }
        }
    }
}
