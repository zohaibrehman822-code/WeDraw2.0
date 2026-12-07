#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors the A reward in the saved scene, never in Play mode.</summary>
    public static class Mode4AppleRewardSetup
    {
        static readonly Color Ink = new Color32(30, 75, 73, 255);
        static readonly Color Mint = new Color32(52, 164, 130, 255);
        static readonly Color PrimaryButton = new Color32(31, 126, 99, 255);
        static TMP_FontAsset font;
        static Sprite circle;
        static Sprite rounded;

        [MenuItem("WeDraw/Mode4/Create or Update Apple Reward")]
        public static void Build()
        {
            if (Mode4SharedPanelSetup.IsConfigured)
            {
                Mode4SharedPanelSetup.Build();
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author the reward in edit mode.");
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            GameObject a = scene.GetRootGameObjects().First(g => g.name == "Mode4DrawingPanel");
            GameObject b = scene.GetRootGameObjects().First(g => g.name == "Mode4DrawingPanelB");
            Transform content = a.transform.Find("Content");
            if (content == null || content.Find("LetterClip") == null || content.Find("LetterTemplate") == null)
                throw new InvalidOperationException("The A board must exist before adding its reward.");
            var tracing = a.GetComponentInChildren<AlphabetTracingController>(true);
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            circle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mode4/sprites/Circle.png");
            rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mode4/sprites/RoundedPanel.png");
            Sprite appleSprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Mode4/sprites/Objects/Apple.png").OfType<Sprite>().First();
            Sprite starSprite = Shape("RewardStar", false);
            Sprite smileSprite = Shape("AppleSmile", true);

            RectTransform panel = Rect("AppleReward", content, Vector2.zero, new Vector2(900, 650));
            panel.SetAsLastSibling();
            var opacity = Component<CanvasGroup>(panel.gameObject);
            opacity.alpha = 0f;
            opacity.interactable = false;
            opacity.blocksRaycasts = true;
            Picture("Paper", panel, Vector2.zero, new Vector2(900, 650), rounded, new Color32(255, 253, 244, 255));
            Label("Praise", panel, new Vector2(0, 284), new Vector2(600, 44), "Well done!", 30, Mint);
            Label("Title", panel, new Vector2(0, 226), new Vector2(700, 80), "<color=#D94332>A</color> for Apple", 64, Ink);
            Picture("AppleGlow", panel, new Vector2(0, 2), new Vector2(370, 370), circle, new Color32(234, 246, 213, 255));
            Picture("AppleShadow", panel, new Vector2(0, -151), new Vector2(180, 24), circle, new Color32(29, 92, 61, 30));
            var appleImage = Picture("Apple", panel, new Vector2(0, 12), new Vector2(286, 322), appleSprite, Color.white);
            appleImage.preserveAspect = true;
            appleImage.raycastTarget = true;
            var appleButton = Button(appleImage);
            appleButton.transition = UnityEngine.UI.Selectable.Transition.None;
            // A friendly face is separate saved artwork; the supplied apple texture stays intact.
            Eye(appleImage.transform, "LeftEye", new Vector2(-35, -20));
            Eye(appleImage.transform, "RightEye", new Vector2(35, -20));
            Picture("Smile", appleImage.transform, new Vector2(0, -53), new Vector2(45, 25), smileSprite, Ink);
            Picture("LeftCheek", appleImage.transform, new Vector2(-57, -45), new Vector2(25, 13), circle, new Color32(255, 163, 132, 165));
            Picture("RightCheek", appleImage.transform, new Vector2(57, -45), new Vector2(25, 13), circle, new Color32(255, 163, 132, 165));
            Label("TapHint", panel, new Vector2(0, -187), new Vector2(550, 42), "Tap the apple!", 28, Ink);
            var retry = TextButton("RetryButton", panel, new Vector2(-188, -265), "Dobara likho", false);
            var next = TextButton("NextButton", panel, new Vector2(188, -265), "Next letter  >", true);

            Vector2[] positions = { new Vector2(-225, 115), new Vector2(222, 131), new Vector2(-253, -58), new Vector2(252, -39), new Vector2(-167, 5), new Vector2(172, -109) };
            var stars = new RectTransform[positions.Length];
            for (int i = 0; i < stars.Length; i++)
            {
                float size = i < 2 ? 54f : 32f;
                stars[i] = Picture("Star" + (i + 1), panel, positions[i], Vector2.one * size, starSprite,
                    i % 2 == 0 ? new Color32(255, 192, 53, 255) : new Color32(247, 164, 46, 255)).rectTransform;
                stars[i].localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? -12f : 15f);
            }

            var reward = Component<AlphabetCompletionReward>(a);
            AudioSource voice = Component<AudioSource>(Rect("RewardVoice", panel, Vector2.zero, Vector2.one).gameObject);
            AudioSource effects = Component<AudioSource>(Rect("RewardEffects", panel, Vector2.zero, Vector2.one).gameObject);
            foreach (AudioSource source in new[] { voice, effects })
            {
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
                source.volume = 0.8f;
            }
            RectTransform template = (RectTransform)content.Find("LetterTemplate");
            RectTransform clip = (RectTransform)content.Find("LetterClip");
            CanvasGroup templateOpacity = Component<CanvasGroup>(template.gameObject);
            CanvasGroup clipOpacity = Component<CanvasGroup>(clip.gameObject);
            var data = new SerializedObject(reward);
            Ref(data, "tracing", tracing);
            Ref(data, "nextLetter", b.GetComponentInChildren<AlphabetTracingController>(true));
            Ref(data, "rewardPanel", panel.gameObject);
            Ref(data, "rewardOpacity", opacity);
            Ref(data, "apple", appleImage.rectTransform);
            Ref(data, "appleButton", appleButton);
            Ref(data, "retryButton", retry);
            Ref(data, "nextButton", next);
            Ref(data, "voiceSource", voice);
            Ref(data, "effectsSource", effects);
            Refs(data, "letterParts", new UnityEngine.Object[] { template, clip });
            Refs(data, "letterOpacity", new UnityEngine.Object[] { templateOpacity, clipOpacity });
            Refs(data, "tracingDetails", new[] { "Instruction", "Stroke1", "Stroke2", "Stroke3" }.Select(n => (UnityEngine.Object)content.Find(n).gameObject).ToArray());
            Refs(data, "stars", stars.Cast<UnityEngine.Object>().ToArray());
            data.ApplyModifiedPropertiesWithoutUndo();
            var tracingData = new SerializedObject(tracing);
            Ref(tracingData, "completionReward", reward);
            tracingData.ApplyModifiedPropertiesWithoutUndo();
            reward.HideReward();
            EditorUtility.SetDirty(reward);
            EditorUtility.SetDirty(tracing);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static void Eye(Transform parent, string name, Vector2 position)
        {
            var eye = Picture(name, parent, position, new Vector2(24, 31), circle, Color.white);
            Picture("Pupil", eye.transform, new Vector2(1, -1), new Vector2(12, 19), circle, Ink);
            Picture("Glint", eye.transform, new Vector2(-1, 4), new Vector2(5, 6), circle, Color.white);
        }

        static UnityEngine.UI.Button TextButton(string name, Transform parent, Vector2 position, string text, bool primary)
        {
            var image = Picture(name, parent, position, new Vector2(340, 78), rounded, primary ? PrimaryButton : new Color32(226, 244, 237, 255));
            image.raycastTarget = true;
            var shadow = Component<UnityEngine.UI.Shadow>(image.gameObject);
            shadow.effectColor = new Color32(20, 83, 65, 45);
            shadow.effectDistance = new Vector2(0, -5);
            Label("Label", image.transform, Vector2.zero, new Vector2(310, 68), text, 32, primary ? Color.white : Ink);
            return Button(image);
        }

        static UnityEngine.UI.Button Button(UnityEngine.UI.Image image)
        {
            var button = Component<UnityEngine.UI.Button>(image.gameObject);
            button.targetGraphic = image;
            var colors = UnityEngine.UI.ColorBlock.defaultColorBlock;
            colors.highlightedColor = new Color(1f, 0.98f, 0.88f);
            colors.pressedColor = new Color(0.82f, 0.91f, 0.84f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            return button;
        }

        static void Ref(SerializedObject data, string name, UnityEngine.Object value) => data.FindProperty(name).objectReferenceValue = value;
        static void Refs(SerializedObject data, string name, UnityEngine.Object[] values)
        {
            var property = data.FindProperty(name);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
        static T Component<T>(GameObject target) where T : UnityEngine.Component
        {
            T existing = target.GetComponent<T>();
            return existing != null ? existing : target.AddComponent<T>();
        }
        static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var old = parent.Find(name);
            var rect = old != null ? (RectTransform)old : (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }
        static UnityEngine.UI.Image Picture(string name, Transform parent, Vector2 position, Vector2 size, Sprite sprite, Color tint)
        {
            var image = Component<UnityEngine.UI.Image>(Rect(name, parent, position, size).gameObject);
            image.sprite = sprite;
            image.color = tint;
            image.raycastTarget = false;
            return image;
        }
        static void Label(string name, Transform parent, Vector2 position, Vector2 size, string text, float fontSize, Color tint)
        {
            var label = Component<TextMeshProUGUI>(Rect(name, parent, position, size).gameObject);
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = tint;
            label.raycastTarget = false;
        }

        static Sprite Shape(string name, bool smile)
        {
            string path = "Assets/Mode4/sprites/" + name + ".png";
            if (!File.Exists(path))
            {
                const int size = 128;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var points = new Vector2[10];
                for (int i = 0; i < 10; i++)
                {
                    float angle = (90f + i * 36f) * Mathf.Deg2Rad;
                    points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i % 2 == 0 ? 0.95f : 0.45f);
                }
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        var p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                        bool inside = false;
                        if (smile)
                        {
                            float curve = -0.55f + 0.85f * p.x * p.x;
                            inside = Mathf.Abs(p.x) < 0.9f && Mathf.Abs(p.y - curve) < 0.095f;
                        }
                        else
                            for (int i = 0, j = 9; i < 10; j = i++)
                                if ((points[i].y > p.y) != (points[j].y > p.y) && p.x < (points[j].x - points[i].x) * (p.y - points[i].y) / (points[j].y - points[i].y) + points[i].x) inside = !inside;
                        texture.SetPixel(x, y, inside ? Color.white : Color.clear);
                    }
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}
#endif
