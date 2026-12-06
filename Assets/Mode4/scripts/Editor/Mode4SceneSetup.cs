#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Creates or updates the saved Mode4 screen entirely in edit mode.</summary>
    public static class Mode4SceneSetup
    {
        const string SpriteFolder = "Assets/Mode4/sprites/";
        const string LetterPath = SpriteFolder + "Alphabets/A (Uppercase).jpeg";
        static readonly Color Ink = new Color32(30, 75, 73, 255);

        [MenuItem("WeDraw/Mode4/Create or Update A Tracing Screen")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Create the tracing UI in edit mode.");
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity")
                throw new System.InvalidOperationException("Open SampleScene2 before creating Mode4.");

            GameObject selection = scene.GetRootGameObjects()
                .SelectMany(g => g.GetComponentsInChildren<Transform>(true))
                .First(t => t.name == "AlphabetSelectionPanel").gameObject;
            Button letterButton = selection.GetComponentsInChildren<Button>(true).First(b => b.name == "A-Button");
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            Sprite letter = CenteredLetterSprite();
            Sprite maskSprite = CreateLetterMask();
            ConfigureSprite(SpriteFolder + "WoodenBoard.png");
            Sprite wood = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "WoodenBoard.png");
            Sprite circle = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "Circle.png");
            Sprite handSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "GuideHand.png");

            GameObject root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Mode4DrawingPanel");
            bool wasActive = root != null && root.activeSelf;
            if (root == null) root = new GameObject("Mode4DrawingPanel", typeof(RectTransform));
            root.SetActive(false);
            Canvas canvas = Component<Canvas>(root);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = Component<CanvasScaler>(root);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            Component<GraphicRaycaster>(root);
            Component<Image>(root).color = new Color32(105, 180, 226, 255);

            Image background = Image("Background", root.transform, Vector2.zero, new Vector2(1600, 900),
                SpriteAt("Assets/NewUI/GameStartPanel/Background.png"), Color.white);
            background.transform.SetAsFirstSibling();
            AspectRatioFitter fit = Component<AspectRatioFitter>(background.gameObject);
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;

            RectTransform content = Rect("Content", root.transform, Vector2.zero, new Vector2(1600, 900));
            RemoveChild(content, "Title");
            RemoveChild(content, "CardShadow");
            Image("BoardPaper", content, Vector2.zero, new Vector2(925, 710), null, Color.white).transform.SetAsFirstSibling();
            Image frame = Image("TracingCard", content, Vector2.zero, new Vector2(1000, 780), wood, Color.white);
            frame.preserveAspect = true;
            frame.transform.SetSiblingIndex(1);
            Image template = Image("LetterTemplate", content, Vector2.zero, new Vector2(600, 600), letter, Color.white);
            template.transform.SetSiblingIndex(2);
            Image clip = Image("LetterClip", content, Vector2.zero, new Vector2(600, 600), maskSprite, Color.white);
            clip.transform.SetSiblingIndex(3);
            Mask mask = Component<Mask>(clip.gameObject);
            mask.showMaskGraphic = false;

            AlphabetTraceGraphic graphic = root.GetComponentInChildren<AlphabetTraceGraphic>(true);
            RectTransform surface = graphic != null ? graphic.rectTransform : Rect("TracingSurface", clip.transform, Vector2.zero, new Vector2(600, 600));
            surface.SetParent(clip.transform, false);
            surface.anchoredPosition = Vector2.zero;
            surface.sizeDelta = new Vector2(600, 600);
            graphic = Component<AlphabetTraceGraphic>(surface.gameObject);
            graphic.raycastTarget = true;
            AlphabetTracingController controller = Component<AlphabetTracingController>(surface.gameObject);
            var graphicData = new SerializedObject(graphic);
            graphicData.FindProperty("strokeWidth").floatValue = 145f;
            Vector2[] starts = { new Vector2(0.1901f, 0.1569f), new Vector2(0.5f, 0.84375f), new Vector2(0.2676f, 0.3522f) };
            Vector2[] ends = { new Vector2(0.5f, 0.84375f), new Vector2(0.8099f, 0.1569f), new Vector2(0.7324f, 0.3522f) };
            SerializedProperty strokes = graphicData.FindProperty("strokes");
            strokes.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                strokes.GetArrayElementAtIndex(i).FindPropertyRelative("start").vector2Value = starts[i];
                strokes.GetArrayElementAtIndex(i).FindPropertyRelative("end").vector2Value = ends[i];
            }
            graphicData.ApplyModifiedPropertiesWithoutUndo();

            // Keep the hand and touch marker outside the letter's stencil mask.
            MoveExistingChild(surface, content, "ResumeMarker");
            MoveExistingChild(surface, content, "GuideHand");
            Image marker = Image("ResumeMarker", content, Vector2.zero, new Vector2(24, 24), circle, Ink);
            Image("MarkerCenter", marker.transform, Vector2.zero, new Vector2(10, 10), circle, Color.white);
            Image hand = Image("GuideHand", content, Vector2.zero, new Vector2(112, 112), handSprite, Color.white);
            hand.preserveAspect = true;
            hand.rectTransform.pivot = new Vector2(0.445f, 0.956f);

            TextMeshProUGUI instruction = Component<TextMeshProUGUI>(
                Rect("Instruction", content, new Vector2(0, 322), new Vector2(600, 45)).gameObject);
            instruction.font = font;
            instruction.fontSize = 27;
            instruction.color = Ink;
            instruction.alignment = TextAlignmentOptions.Center;
            instruction.raycastTarget = false;
            Image[] indicators = new Image[3];
            for (int i = 0; i < 3; i++)
                indicators[i] = Image("Stroke" + (i + 1), content, new Vector2((i - 1) * 32, -337),
                    new Vector2(18, 18), circle, Ink);

            Image splash = Image("BlueSplash", content, new Vector2(0, 443), new Vector2(660, 127),
                SpriteAt("Assets/NewUI/GameStartPanel/Blue-Splash-1.png"), Color.white);
            splash.preserveAspect = true;
            Image paint = Image("YellowSplash", content, new Vector2(-683, -365), new Vector2(230, 151),
                SpriteAt("Assets/NewUI/GameStartPanel/Leftt-splash-1.png"), Color.white);
            paint.preserveAspect = true;
            Button back = IconButton("BackButton", content, new Vector2(-480, 345),
                "Assets/NewUI/GameMainMenu/Back-Button-1.png");
            Button reset = IconButton("ResetButton", content, new Vector2(480, 345), "Assets/Refresh-Button.png");

            var data = new SerializedObject(controller);
            data.FindProperty("traceGraphic").objectReferenceValue = graphic;
            data.FindProperty("guideHand").objectReferenceValue = hand.rectTransform;
            data.FindProperty("startMarker").objectReferenceValue = marker.rectTransform;
            data.FindProperty("instruction").objectReferenceValue = instruction;
            data.FindProperty("tracingPanel").objectReferenceValue = root;
            data.FindProperty("selectionPanel").objectReferenceValue = selection;
            SerializedProperty dots = data.FindProperty("strokeIndicators");
            dots.arraySize = 3;
            for (int i = 0; i < 3; i++) dots.GetArrayElementAtIndex(i).objectReferenceValue = indicators[i];
            data.ApplyModifiedPropertiesWithoutUndo();
            EnsureListener(back.onClick, controller.Close);
            EnsureListener(reset.onClick, controller.ResetTracing);
            EnsureListener(letterButton.onClick, controller.Open);
            controller.ResetTracing();
            root.SetActive(wasActive);
            EditorUtility.SetDirty(letterButton);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject = root;
        }

        static T Component<T>(GameObject target) where T : UnityEngine.Component
        {
            T component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            Transform existing = parent.Find(name);
            var rect = existing != null ? (RectTransform)existing : (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        static Image Image(string name, Transform parent, Vector2 position, Vector2 size, Sprite sprite, Color color)
        {
            Image image = Component<Image>(Rect(name, parent, position, size).gameObject);
            image.sprite = sprite;
            image.type = UnityEngine.UI.Image.Type.Simple;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static Button IconButton(string name, Transform parent, Vector2 position, string spritePath)
        {
            Image image = Image(name, parent, position, new Vector2(110, 110), SpriteAt(spritePath), Color.white);
            image.preserveAspect = true;
            image.raycastTarget = true;
            RemoveChild(image.transform, "Label");
            Button button = Component<Button>(image.gameObject);
            button.targetGraphic = image;
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.pressedColor = new Color32(200, 220, 230, 255);
            colors.selectedColor = Color.white;
            button.colors = colors;
            image.transform.SetAsLastSibling();
            return button;
        }

        static void EnsureListener(UnityEvent action, UnityAction listener)
        {
            for (int i = 0; i < action.GetPersistentEventCount(); i++)
                if (action.GetPersistentTarget(i) == (listener.Target as Object) &&
                    action.GetPersistentMethodName(i) == listener.Method.Name) return;
            UnityEventTools.AddPersistentListener(action, listener);
        }

        static void RemoveChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null) Object.DestroyImmediate(child.gameObject);
        }

        static void MoveExistingChild(Transform previousParent, Transform parent, string name)
        {
            Transform child = previousParent.Find(name);
            if (child != null) child.SetParent(parent, false);
        }

        static Sprite SpriteAt(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new System.InvalidOperationException("Missing sprite: " + path);
            return sprite;
        }

        static void ConfigureSprite(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        static Sprite CenteredLetterSprite()
        {
            const string path = SpriteFolder + "Alphabets/A_Centered.asset";
            Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(LetterPath);
            // Crop only the unused side margins through sprite metadata, preserving the supplied image.
            Rect crop = new Rect((texture.width - texture.height) * 0.5f, 0, texture.height, texture.height);
            Sprite sprite = Sprite.Create(texture, crop, new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            sprite.name = "A_Centered";
            AssetDatabase.CreateAsset(sprite, path);
            return sprite;
        }

        static Sprite CreateLetterMask()
        {
            Texture2D source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(LetterPath));
            Color32[] pixels = source.GetPixels32();
            int width = source.width;
            int height = source.height;
            bool[] outside = new bool[pixels.Length];
            FloodWhite(pixels, width, height, 0, outside);
            // The enclosed triangle is background as well.
            FloodWhite(pixels, width, height, (int)(height * 0.6f) * width + width / 2, outside);
            int offset = (width - height) / 2;
            Color32[] mask = new Color32[height * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < height; x++)
                {
                    int index = y * width + x + offset;
                    byte alpha = outside[index] || pixels[index].r < 245 ? (byte)0 : (byte)255;
                    mask[y * height + x] = new Color32(255, 255, 255, alpha);
                }
            }
            Texture2D output = new Texture2D(height, height, TextureFormat.RGBA32, false);
            output.SetPixels32(mask);
            output.Apply();
            string path = SpriteFolder + "Alphabets/A_TraceMask.png";
            File.WriteAllBytes(path, output.EncodeToPNG());
            Object.DestroyImmediate(source);
            Object.DestroyImmediate(output);
            AssetDatabase.ImportAsset(path);
            ConfigureSprite(path);
            return SpriteAt(path);
        }

        static void FloodWhite(Color32[] pixels, int width, int height, int seed, bool[] visited)
        {
            var queue = new Queue<int>();
            QueueWhite(seed, pixels, visited, queue);
            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                int x = index % width;
                if (x > 0) QueueWhite(index - 1, pixels, visited, queue);
                if (x < width - 1) QueueWhite(index + 1, pixels, visited, queue);
                if (index >= width) QueueWhite(index - width, pixels, visited, queue);
                if (index < width * (height - 1)) QueueWhite(index + width, pixels, visited, queue);
            }
        }

        static void QueueWhite(int index, Color32[] pixels, bool[] visited, Queue<int> queue)
        {
            if (visited[index] || pixels[index].r < 128) return;
            visited[index] = true;
            queue.Enqueue(index);
        }
    }
}
#endif


