#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors D/E/F lesson assets and extends the existing saved shared board.</summary>
    public static class Mode4ExtendedAlphabetSetup
    {
        [MenuItem("WeDraw/Mode4/Create or Update D E and F")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author the lessons in edit mode.");
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Mode4/materials/StrokeProgress.mat");
            if (material == null) throw new InvalidOperationException("Missing existing stroke-progress material.");
            var words = new[] { "Duck", "Egg", "Fish" };
            var rewards = new[] { "Duck.png", "Egg.jpeg", "Fish.png" };
            for (int i = 0; i < 3; i++)
            {
                string letter = ((char)('D' + i)).ToString();
                string path = "Assets/Mode4/Data/Letter_" + letter + ".asset";
                // Preserve Inspector edits and GUIDs when this authoring command is rerun.
                if (AssetDatabase.LoadAssetAtPath<AlphabetLesson>(path) != null) continue;
                var reward = AssetDatabase.LoadAllAssetsAtPath("Assets/Mode4/sprites/Objects/" + rewards[i]).OfType<Sprite>().FirstOrDefault();
                if (reward == null) throw new InvalidOperationException("Missing reward sprite: " + rewards[i]);
                Vector2[][] paths = Mode4AlphabetSetup.CreatePaths(letter);
                Texture2D atlas;
                var clip = Mode4AlphabetSetup.CreateMasks(letter, paths, out atlas);
                var lesson = ScriptableObject.CreateInstance<AlphabetLesson>();
                lesson.letter = letter;
                lesson.letterSprite = Mode4AlphabetSetup.CenteredSprite(letter);
                lesson.clipSprite = clip;
                lesson.strokeMasks = atlas;
                lesson.inkMaterial = material;
                lesson.useProgressTexture = true;
                lesson.rewardPicture = reward;
                lesson.rewardWord = words[i];
                lesson.showAppleFace = false;
                lesson.strokes = paths.Select((points, index) => new AlphabetTraceGraphic.Stroke {
                    start = points[0], end = points[points.Length - 1], points = points,
                    liftBefore = index > 0,
                    instruction = index == 0 ? "Trace down" : letter == "D" ? "Follow the curve" : "Trace across"
                }).ToArray();
                AssetDatabase.CreateAsset(lesson, path);
            }
            AssetDatabase.SaveAssets();
            Mode4SharedPanelSetup.Build();
        }
    }
}
#endif
