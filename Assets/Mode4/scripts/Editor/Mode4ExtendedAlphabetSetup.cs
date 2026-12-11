#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors additional lesson assets and extends the existing saved shared board.</summary>
    public static class Mode4ExtendedAlphabetSetup
    {
        [MenuItem("WeDraw/Mode4/Create or Update D E and F")]
        public static void Build()
        {
            BuildLessons('D', new[] { "Duck", "Egg", "Fish" }, new[] { "Duck.png", "Egg.jpeg", "Fish.png" });
        }

        [MenuItem("WeDraw/Mode4/Create or Update G H and I")]
        public static void BuildGHI()
        {
            BuildLessons('G', new[] { "Goat", "House", "Igloo" }, new[] { "Goat.png", "House.png", "Igloo.png" });
        }

        [MenuItem("WeDraw/Mode4/Create or Update J K and L")]
        public static void BuildJKL()
        {
            BuildLessons('J', new[] { "Jam", "Kite", "Lion" }, new[] { "Jam.png", "Kite.png", "Lion.png" });
        }

        [MenuItem("WeDraw/Mode4/Create or Update M through R")]
        public static void BuildMNOPQR()
        {
            BuildLessons('M', new[] { "Mushroom", "Nuts", "Octopus", "Parrot", "Queen", "Robot" },
                new[] { "Mushroom.png", "Nuts.png", "Octopus.png", "Parrot.png", "Queen.png", "Robot.png" });
        }

        [MenuItem("WeDraw/Mode4/Create or Update S through Z")]
        public static void BuildSTUVWXYZ()
        {
            BuildLessons('S', new[] { "Socks", "Table", "Umbrella", "Vase", "Whale", "X-ray Fish", "Yoyo", "Zebra" },
                new[] { "Socks.png", "Table.png", "Umbrella.png", "Vase.png", "Whale.png", "Xray fish.png", "Yoyo.png", "Zebra.png" });
        }

        static void BuildLessons(char first, string[] words, string[] rewards)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author the lessons in edit mode.");
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Mode4/materials/StrokeProgress.mat");
            if (material == null) throw new InvalidOperationException("Missing existing stroke-progress material.");
            for (int i = 0; i < rewards.Length; i++)
            {
                string letter = ((char)(first + i)).ToString();
                string path = "Assets/Mode4/Data/Letter_" + letter + ".asset";
                // Preserve Inspector edits and GUIDs when this authoring command is rerun.
                if (AssetDatabase.LoadAssetAtPath<AlphabetLesson>(path) != null) continue;
                var reward = RewardPicture(rewards[i]);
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
                    instruction = letter == "S" ? "Follow the curve"
                        : letter == "U" ? "Down, around, then up"
                        : letter == "V" ? "Down, then up"
                        : letter == "W" ? "Down, up, down, up"
                        : letter == "X" ? "Follow the diagonal"
                        : letter == "Y" ? (index == 0 ? "Trace to the middle" : "To the middle, then down")
                        : letter == "Z" ? "Across, down, across"
                        : letter == "M" && index == 1 ? "Down, up, then down"
                        : letter == "N" && index == 1 ? "Down across, then up"
                        : letter == "O" || letter == "Q" && index == 0 ? "Go all the way around"
                        : letter == "Q" || letter == "R" && index == 2 ? "Follow the diagonal"
                        : (letter == "P" || letter == "R") && index == 1 ? "Follow the curve"
                        : letter == "J" && index == 0 ? "Trace down and around"
                        : letter == "K" && index > 0 ? "Follow the diagonal"
                        : letter == "L" ? "Trace down, then right"
                        : letter == "G" || letter == "D" && index > 0 ? "Follow the curve"
                        : index == 0 || letter == "H" && index == 1 ? "Trace down" : "Trace across"
                }).ToArray();
                AssetDatabase.CreateAsset(lesson, path);
            }
            AssetDatabase.SaveAssets();
            Mode4SharedPanelSetup.Build();
        }

        static Sprite RewardPicture(string filename)
        {
            string sourcePath = "Assets/Mode4/sprites/Objects/" + filename;
            if (filename != "Whale.png")
                return AssetDatabase.LoadAllAssetsAtPath(sourcePath).OfType<Sprite>()
                    .OrderByDescending(s => s.rect.width * s.rect.height).FirstOrDefault();
            // Preserve the supplied importer/slice IDs; its first slice is only a tiny stray fragment.
            const string path = "Assets/Mode4/sprites/Objects/Whale_Reward.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(sourcePath);
            if (texture == null) return null;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect);
            sprite.name = "Whale_Reward";
            AssetDatabase.CreateAsset(sprite, path);
            return sprite;
        }
    }
}
#endif
