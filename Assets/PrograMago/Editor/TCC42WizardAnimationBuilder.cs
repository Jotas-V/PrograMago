using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace PrograMago.Editor
{
    public static class TCC42WizardAnimationBuilder
    {
        private const string ArtRoot = "Assets/PrograMago/Art/Characters/";

        [MenuItem("PrograMago/Art/Integrate TCC-42 Wizard Animations")]
        public static void Build()
        {
            foreach (string form in new[] { "Mago", "Piromante", "Hidromante", "Eletromante" })
            {
                string sheetName = form == "Mago" ? "Mago-Base" : form;
                string originalPath = ArtRoot + sheetName + "-AnimSheet.png";
                string additionalPath = ArtRoot + sheetName + "-AdditionalFrames.png";
                var originalImporter = (TextureImporter)AssetImporter.GetAtPath(originalPath);
                var additionalImporter = (TextureImporter)AssetImporter.GetAtPath(additionalPath);
                // Keep the same world-space canvas as the original 362px cells.
                additionalImporter.spritePixelsPerUnit = originalImporter.spritePixelsPerUnit * 512f / 362f;
                additionalImporter.filterMode = FilterMode.Point;
                additionalImporter.mipmapEnabled = false;
                additionalImporter.textureCompression = TextureImporterCompression.Uncompressed;
                additionalImporter.SaveAndReimport();
                Sprite[] originals = AssetDatabase.LoadAllAssetsAtPath(originalPath).OfType<Sprite>().ToArray();
                Sprite[] additions = AssetDatabase.LoadAllAssetsAtPath(additionalPath).OfType<Sprite>().ToArray();
                foreach (string state in new[] { "Idle", "Walk", "Attack" })
                {
                    string path = ArtRoot + "Animations/" + form + "-" + state + ".anim";
                    AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                    if (clip == null) throw new InvalidOperationException("Missing clip: " + path);
                    // Insert the new poses within the cycle, preserving original relative order.
                    int[] order = state == "Attack" ? new[] { 0, 4, 1, 5, 2, 3 } : new[] { 0, 4, 1, 2, 5, 3 };
                    var keys = order.Select((index, position) => new ObjectReferenceKeyframe
                    {
                        time = position / 12f,
                        value = (index < 4 ? originals : additions).Single(sprite =>
                            sprite.name == form + "_" + state + "_" + index)
                    }).ToArray();
                    if (state == "Idle") {
                        PrepareIdle(clip, keys.Select(key => (Sprite)key.value).ToArray());
                        continue;
                    }
                    clip.frameRate = 12f;
                    AnimationUtility.SetObjectReferenceCurve(clip,
                        EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
                    var settings = AnimationUtility.GetAnimationClipSettings(clip);
                    settings.startTime = 0f;
                    settings.stopTime = 0.5f;
                    settings.loopTime = state != "Attack";
                    AnimationUtility.SetAnimationClipSettings(clip, settings);
                    EditorUtility.SetDirty(clip);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log("Wizard clips integrated; idle uses a breathing loop, walk and attack retain their 0.5s cycles.");
        }

        [MenuItem("PrograMago/Art/Polish Wizard Idle Cycles")]
        public static void BuildIdleCycles()
        {
            foreach (string form in new[] { "Mago", "Piromante", "Hidromante", "Eletromante" }) {
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ArtRoot + "Animations/" + form + "-Idle.anim");
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                var poses = AnimationUtility.GetObjectReferenceCurve(clip,binding)
                    .Select(key => (Sprite)key.value).Distinct().ToArray();
                if (poses.Length != 6) throw new InvalidOperationException("Expected six idle poses: " + form);
                PrepareIdle(clip,poses);
            }
            AssetDatabase.SaveAssets();
        }

        private static void PrepareIdle(AnimationClip clip, Sprite[] poses)
        {
            int[] order = { 0,1,2,3,4,5,4,3,2,1,0 };
            int[] ticks = { 0,2,3,4,5,6,8,9,10,11,12 };
            var keys = order.Select((pose,index) => new ObjectReferenceKeyframe {
                time = ticks[index]/24f, value = poses[pose]
            }).ToArray();
            clip.frameRate = 24;
            AnimationUtility.SetObjectReferenceCurve(clip,
                EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.startTime = 0; settings.stopTime = 14f/24f; settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            EditorUtility.SetDirty(clip);
        }
    }
}
