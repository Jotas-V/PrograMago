using System;
using System.Linq;
using PrograMago.UnityIntegration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PrograMago.Editor
{
    public static class TCC50PresentationAuthoring
    {
        [MenuItem("PrograMago/Preparar apresentação salva")]
        public static void PrepareScenes()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Encerre o Play antes de preparar as cenas.");
            for (int i=0;i<SceneManager.sceneCount;i++)
                if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Salve a cena aberta antes de preparar a apresentação.");
            string previous = SceneManager.GetActiveScene().path;
            foreach (string path in new[] { "Assets/Scenes/MainScene.unity", "Assets/Scenes/MapScene.unity",
                "Assets/Scenes/GrimoireScene.unity", "Assets/Scenes/MenuScene.unity" }) {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) continue;
                var scene = EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                GameFontTheme.PrepareScene(scene);
                var game = scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<GameplayBootstrapper>(true)).FirstOrDefault();
                if (game != null) {
                    game.PrepareScenePresentation();
                    var preview = scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).First(item=>item.name=="BonecoPreview");
                    var catalog = Resources.Load<TCC40VisualCatalog>("Visuals/TCC40VisualCatalog");
                    preview.GetComponent<SpriteRenderer>().sprite = catalog.trainingDummyIdleSprite;
                    preview.GetComponent<SpriteRenderer>().color = Color.white;
                    var mage = scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).First(item=>item.name=="MagoPreview");
                    float height = mage.GetComponent<SpriteRenderer>().bounds.size.y;
                    preview.localScale = Vector3.one * (height / (catalog.trainingDummyIdleSprite.bounds.size.y * preview.parent.lossyScale.y));
                    game.RefreshEditorArena(mage.gameObject,preview.gameObject);
                }
                foreach (var map in scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<LevelMapView>(true))) map.PreparePixelLabels();
                GameFontTheme.PrepareScene(scene);
                Canvas.ForceUpdateCanvases();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);
        }
    }
}
