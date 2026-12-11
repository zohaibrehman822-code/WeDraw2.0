#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Migrates authored letter panels to data assets and one saved board.</summary>
    public static class Mode4SharedPanelSetup
    {
        const string DataFolder = "Assets/Mode4/Data";
        public static bool IsConfigured => UnityEngine.SceneManagement.SceneManager.GetActiveScene()
            .GetRootGameObjects().Any(g => g.GetComponentsInChildren<AlphabetLessonPanel>(true).Length > 0);

        [MenuItem("WeDraw/Mode4/Create or Update Shared Alphabet Panel")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author the shared panel in edit mode.");
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            var roots = scene.GetRootGameObjects();
            var sceneTransforms = roots.SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
            GameObject board = Mode4GuideCanvasSetup.FindBoard(scene);
            var legacyPanels = new[] { "Mode4DrawingPanelB", "Mode4DrawingPanelC" }
                .Select(n => sceneTransforms.FirstOrDefault(t => t.name == n))
                .Where(t => t != null).Select(t => t.gameObject).ToArray();
            Transform selection = roots.SelectMany(g => g.GetComponentsInChildren<Transform>(true))
                .First(t => t.name == "AlphabetSelectionPanel");
            if (!AssetDatabase.IsValidFolder(DataFolder)) AssetDatabase.CreateFolder("Assets/Mode4", "Data");
            int lessonCount = 3;
            while (lessonCount < 26 && AssetDatabase.LoadAssetAtPath<AlphabetLesson>(DataFolder + "/Letter_" + (char)('A' + lessonCount) + ".asset") != null) lessonCount++;
            var lessons = new AlphabetLesson[lessonCount];
            for (int i = 0; i < lessons.Length; i++)
            {
                string letter = ((char)('A' + i)).ToString();
                string path = DataFolder + "/Letter_" + letter + ".asset";
                lessons[i] = AssetDatabase.LoadAssetAtPath<AlphabetLesson>(path);
                if (lessons[i] == null)
                {
                    GameObject source = i == 0 ? board : legacyPanels.FirstOrDefault(g => g.name == "Mode4DrawingPanel" + letter);
                    if (source == null) throw new InvalidOperationException("No authored tracing data for " + letter);
                    lessons[i] = ExportLesson(source, letter);
                    AssetDatabase.CreateAsset(lessons[i], path);
                }
                if (!lessons[i].HasTracingData) throw new InvalidOperationException("Incomplete lesson asset: " + path);
            }

            Transform content = board.transform.Find("Content");
            var boardRect = (RectTransform)board.transform;
            boardRect.anchorMin = boardRect.anchorMax = boardRect.pivot = new Vector2(0.5f, 0.5f);
            boardRect.anchoredPosition = Vector2.zero;
            boardRect.sizeDelta = new Vector2(1600f, 900f);
            var boardLayout = board.GetComponent<AlphabetBoardLayout>();
            if (boardLayout == null) boardLayout = board.AddComponent<AlphabetBoardLayout>();
            var background = (board.transform.Find("BG") ?? board.transform.Find("Background")).GetComponent<UnityEngine.UI.Image>();
            var backgroundFit = background.GetComponent<UnityEngine.UI.AspectRatioFitter>();
            if (backgroundFit != null) backgroundFit.enabled = false;
            background.rectTransform.anchorMin = background.rectTransform.anchorMax = background.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            background.rectTransform.anchoredPosition = Vector2.zero;
            var layoutData = new SerializedObject(boardLayout);
            Ref(layoutData, "background", background);
            layoutData.ApplyModifiedPropertiesWithoutUndo();
            boardLayout.FitToParent();
            var tracing = board.GetComponentInChildren<AlphabetTracingController>(true);
            var graphic = board.GetComponentInChildren<AlphabetTraceGraphic>(true);
            var reward = board.GetComponent<AlphabetCompletionReward>();
            if (reward == null) throw new InvalidOperationException("Author the existing apple reward before migration.");
            ConfigureBalloons(board, reward);
            var shared = board.GetComponent<AlphabetLessonPanel>();
            if (shared == null) shared = board.AddComponent<AlphabetLessonPanel>();
            var sharedData = new SerializedObject(shared);
            Refs(sharedData, "lessons", lessons.Cast<UnityEngine.Object>().ToArray());
            Ref(sharedData, "currentLesson", lessons[0]);
            Ref(sharedData, "tracing", tracing);
            Ref(sharedData, "traceGraphic", graphic);
            Ref(sharedData, "letterTemplate", content.Find("LetterTemplate").GetComponent<UnityEngine.UI.Image>());
            Ref(sharedData, "letterClip", content.Find("LetterClip").GetComponent<UnityEngine.UI.Image>());
            Ref(sharedData, "reward", reward);
            sharedData.ApplyModifiedPropertiesWithoutUndo();

            Transform rewardRoot = content.Find("CompletionReward") ?? content.Find("AppleReward");
            if (rewardRoot == null) throw new InvalidOperationException("Missing saved reward layout.");
            rewardRoot.name = "CompletionReward";
            Transform objectRoot = rewardRoot.Find("RewardObject") ?? rewardRoot.Find("Apple");
            objectRoot.name = "RewardObject";
            ConfigureCompletionLayout(content, rewardRoot, objectRoot);
            var rewardData = new SerializedObject(reward);
            // Audio must be active before the initially hidden reward artwork is revealed.
            foreach (string field in new[] { "voiceSource", "effectsSource" })
            {
                var source = rewardData.FindProperty(field).objectReferenceValue as AudioSource;
                if (source != null) source.transform.SetParent(board.transform, false);
            }
            Ref(rewardData, "lesson", lessons[0]);
            Ref(rewardData, "lessonPanel", shared);
            Ref(rewardData, "nextLetter", null);
            Ref(rewardData, "rewardImage", objectRoot.GetComponent<UnityEngine.UI.Image>());
            Ref(rewardData, "title", rewardRoot.Find("Title").GetComponent<TMPro.TMP_Text>());
            Ref(rewardData, "tapHint", rewardRoot.Find("TapHint").GetComponent<TMPro.TMP_Text>());
            Ref(rewardData, "nextLabel", rewardRoot.Find("NextButton/Label").GetComponent<TMPro.TMP_Text>());
            Refs(rewardData, "appleFace", new[] { "LeftEye", "RightEye", "Smile", "LeftCheek", "RightCheek" }
                .Select(n => (UnityEngine.Object)objectRoot.Find(n).gameObject).ToArray());
            rewardData.ApplyModifiedPropertiesWithoutUndo();

            ConfigureStrokeIndicators(content, tracing, reward, lessons.Max(l => l.strokes.Length));

            for (int i = 0; i < lessons.Length; i++)
            {
                if (selection.Find(lessons[i].letter + "-Button") == null)
                {
                    var copy = UnityEngine.Object.Instantiate(selection.Find("A-Button").gameObject, selection);
                    copy.name = lessons[i].letter + "-Button";
                    var copyButton = copy.GetComponent<UnityEngine.UI.Button>();
                    for (int p = copyButton.onClick.GetPersistentEventCount() - 1; p >= 0; p--)
                        UnityEventTools.RemovePersistentListener(copyButton.onClick, p);
                }
                var button = selection.Find(lessons[i].letter + "-Button").GetComponent<UnityEngine.UI.Button>();
                if (lessons.Length > 3)
                {
                    var rect = (RectTransform)button.transform;
                    rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
                    bool threeRows = lessons.Length > 6;
                    bool fourRows = lessons.Length > 18;
                    int columns = fourRows ? 7 : lessons.Length > 12 ? 6 : lessons.Length > 9 ? 4 : 3;
                    int row = i / columns;
                    int rowCount = Mathf.Min(columns, lessons.Length - row * columns);
                    float pitch = fourRows ? 100f : columns == 6 ? 120f : 185f;
                    rect.anchoredPosition = new Vector2((i % columns - (rowCount - 1) * 0.5f) * pitch,
                        fourRows ? 77f - row * 74f : threeRows ? 65f - row * 98f : i < 3 ? 65f : -85f);
                    rect.sizeDelta = new Vector2(fourRows ? 88f : columns == 6 ? 102f : 150f, fourRows ? 62f : threeRows ? 80f : 120f);
                    rect.localScale = Vector3.one;
                    button.GetComponentInChildren<TMPro.TMP_Text>(true).text = lessons[i].letter;
                    if (threeRows) button.GetComponentInChildren<TMPro.TMP_Text>(true).fontSize = fourRows ? 52f : 64f;
                }
                var entry = button.GetComponent<AlphabetLessonButton>();
                if (entry == null) entry = button.gameObject.AddComponent<AlphabetLessonButton>();
                var entryData = new SerializedObject(entry);
                Ref(entryData, "panel", shared);
                Ref(entryData, "lesson", lessons[i]);
                entryData.ApplyModifiedPropertiesWithoutUndo();
                for (int p = button.onClick.GetPersistentEventCount() - 1; p >= 0; p--)
                    if (button.onClick.GetPersistentTarget(p) is AlphabetTracingController || button.onClick.GetPersistentTarget(p) is AlphabetLessonButton)
                        UnityEventTools.RemovePersistentListener(button.onClick, p);
                UnityEventTools.AddPersistentListener(button.onClick, entry.OpenLesson);
                EditorUtility.SetDirty(button);
                EditorUtility.SetDirty(entry);
            }

            // Check external references before removing the two obsolete scene hierarchies.
            var obsolete = new HashSet<UnityEngine.Object>();
            foreach (GameObject old in legacyPanels)
                foreach (Transform child in old.GetComponentsInChildren<Transform>(true))
                {
                    obsolete.Add(child.gameObject);
                    foreach (Component component in child.GetComponents<Component>()) if (component != null) obsolete.Add(component);
                }
            foreach (GameObject root in roots.Where(r => !legacyPanels.Contains(r)))
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null || obsolete.Contains(component)) continue;
                    var serialized = new SerializedObject(component);
                    var property = serialized.GetIterator();
                    while (property.Next(true))
                        if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null && obsolete.Contains(property.objectReferenceValue))
                            throw new InvalidOperationException("External reference to an obsolete panel: " + component.name + "/" + component.GetType().Name + "." + property.propertyPath);
                }
            foreach (GameObject old in legacyPanels) UnityEngine.Object.DestroyImmediate(old);

            // Save a neutral default; selection buttons load their own data before opening.
            board.SetActive(false);
            graphic.ApplyLesson(lessons[0]);
            content.Find("LetterTemplate").GetComponent<UnityEngine.UI.Image>().sprite = lessons[0].letterSprite;
            content.Find("LetterClip").GetComponent<UnityEngine.UI.Image>().sprite = lessons[0].clipSprite;
            tracing.SetDemoSpeed(lessons[0].demoSpeed);
            reward.ConfigureLesson(lessons[0], shared);
            tracing.ResetTracing();
            Mode4GuideCanvasSetup.ApplyLayout(board);
            EditorUtility.SetDirty(shared);
            EditorUtility.SetDirty(tracing);
            EditorUtility.SetDirty(graphic);
            EditorUtility.SetDirty(reward);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeObject = lessons[0];
        }

        static void ConfigureStrokeIndicators(Transform content, AlphabetTracingController tracing,
            AlphabetCompletionReward reward, int count)
        {
            count = Mathf.Max(3, count);
            var indicators = new UnityEngine.Object[count];
            for (int i = 0; i < count; i++)
            {
                var dot = content.Find("Stroke" + (i + 1));
                if (dot == null)
                {
                    dot = UnityEngine.Object.Instantiate(content.Find("Stroke1").gameObject, content).transform;
                    dot.name = "Stroke" + (i + 1);
                }
                indicators[i] = dot.GetComponent<UnityEngine.UI.Image>();
            }
            var tracingData = new SerializedObject(tracing);
            Refs(tracingData, "strokeIndicators", indicators);
            tracingData.ApplyModifiedPropertiesWithoutUndo();
            var rewardData = new SerializedObject(reward);
            Refs(rewardData, "tracingDetails", new[] { (UnityEngine.Object)content.Find("Instruction").gameObject }
                .Concat(indicators.Select(o => (UnityEngine.Object)((Component)o).gameObject)).ToArray());
            rewardData.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ConfigureBalloons(GameObject board, AlphabetCompletionReward reward)
        {
            Sprite sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/Mode4/sprites/Objects/Ballon.png").OfType<Sprite>().FirstOrDefault();
            if (sprite == null) throw new InvalidOperationException("Missing balloon sprite at Assets/Mode4/sprites/Objects/Ballon.png");
            Transform existing = board.transform.Find("CelebrationBalloons");
            var area = existing != null ? (RectTransform)existing :
                (RectTransform)new GameObject("CelebrationBalloons", typeof(RectTransform)).transform;
            area.SetParent(board.transform, false);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.pivot = new Vector2(0.5f, 0.5f);
            area.anchoredPosition = area.sizeDelta = Vector2.zero;
            area.SetAsLastSibling();
            var group = area.GetComponent<CanvasGroup>();
            if (group == null) group = area.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            var balloons = new UnityEngine.Object[5];
            for (int i = 0; i < balloons.Length; i++)
            {
                Transform old = area.Find("Balloon" + (i + 1));
                var rect = old != null ? (RectTransform)old :
                    (RectTransform)new GameObject("Balloon" + (i + 1), typeof(RectTransform)).transform;
                rect.SetParent(area, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(95f, 164f) * (i % 2 == 0 ? 1f : 0.88f);
                rect.anchoredPosition = Vector2.zero;
                var image = rect.GetComponent<UnityEngine.UI.Image>();
                if (image == null) image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;
                rect.gameObject.SetActive(false);
                balloons[i] = rect;
            }
            var celebration = board.GetComponent<AlphabetBalloonCelebration>();
            if (celebration == null) celebration = board.AddComponent<AlphabetBalloonCelebration>();
            var data = new SerializedObject(celebration);
            Ref(data, "flightArea", area);
            Refs(data, "balloons", balloons);
            data.ApplyModifiedPropertiesWithoutUndo();
            var rewardData = new SerializedObject(reward);
            Ref(rewardData, "balloonCelebration", celebration);
            rewardData.ApplyModifiedPropertiesWithoutUndo();
            celebration.StopCelebration();
            EditorUtility.SetDirty(celebration);
        }

        static void ConfigureCompletionLayout(Transform content, Transform rewardRoot, Transform objectRoot)
        {
            // Use the existing board paper, so reward text can render above the letter's
            // white image rectangle without another opaque panel covering the filled ink.
            content.Find("LetterTemplate").SetAsLastSibling();
            content.Find("LetterClip").SetAsLastSibling();
            rewardRoot.SetAsLastSibling();
            rewardRoot.Find("Paper").gameObject.SetActive(false);
            ((RectTransform)objectRoot).anchoredPosition = new Vector2(215f, 12f);
            ((RectTransform)rewardRoot.Find("AppleGlow")).anchoredPosition = new Vector2(215f, 2f);
            ((RectTransform)rewardRoot.Find("AppleShadow")).anchoredPosition = new Vector2(215f, -151f);
            var hint = (RectTransform)rewardRoot.Find("TapHint");
            hint.anchoredPosition = new Vector2(215f, -187f);
            hint.sizeDelta = new Vector2(410f, 42f);
            Vector2[] stars =
            {
                new Vector2(-395f, 150f), new Vector2(400f, 140f),
                new Vector2(-395f, -125f), new Vector2(400f, -110f),
                new Vector2(-45f, 60f), new Vector2(40f, -85f)
            };
            for (int i = 0; i < stars.Length; i++)
            {
                Transform star = rewardRoot.Find("Star" + (i + 1)) ?? content.Find("RewardStar" + (i + 1));
                star.SetParent(content, false);
                star.name = "RewardStar" + (i + 1);
                ((RectTransform)star).anchoredPosition = stars[i];
                star.SetAsLastSibling();
            }
            // Guidance must remain above the template while the child is tracing.
            foreach (string name in new[] { "Instruction", "Stroke1", "Stroke2", "Stroke3", "StartHalo", "DirectionArrow", "ResumeMarker", "GuideHand", "BackButton", "ResetButton" })
                content.Find(name).SetAsLastSibling();
        }

        static AlphabetLesson ExportLesson(GameObject source, string letter)
        {
            var lesson = ScriptableObject.CreateInstance<AlphabetLesson>();
            lesson.letter = letter;
            var content = source.transform.Find("Content");
            lesson.letterSprite = content.Find("LetterTemplate").GetComponent<UnityEngine.UI.Image>().sprite;
            lesson.clipSprite = content.Find("LetterClip").GetComponent<UnityEngine.UI.Image>().sprite;
            var graphic = source.GetComponentInChildren<AlphabetTraceGraphic>(true);
            var data = new SerializedObject(graphic);
            lesson.strokeMasks = data.FindProperty("strokeMasks").objectReferenceValue as Texture2D;
            lesson.inkMaterial = data.FindProperty("m_Material").objectReferenceValue as Material;
            lesson.inkColor = data.FindProperty("inkColor").colorValue;
            lesson.useProgressTexture = data.FindProperty("useProgressTexture").boolValue;
            var strokes = data.FindProperty("strokes");
            lesson.strokes = new AlphabetTraceGraphic.Stroke[strokes.arraySize];
            for (int i = 0; i < strokes.arraySize; i++)
            {
                var stroke = strokes.GetArrayElementAtIndex(i);
                var points = stroke.FindPropertyRelative("points");
                var path = new Vector2[points.arraySize];
                for (int p = 0; p < path.Length; p++) path[p] = points.GetArrayElementAtIndex(p).vector2Value;
                lesson.strokes[i] = new AlphabetTraceGraphic.Stroke
                {
                    start = stroke.FindPropertyRelative("start").vector2Value,
                    end = stroke.FindPropertyRelative("end").vector2Value,
                    points = path,
                    liftBefore = graphic.RequiresLiftBefore(i),
                    instruction = graphic.GetInstruction(i)
                };
            }
            var controller = new SerializedObject(source.GetComponentInChildren<AlphabetTracingController>(true));
            lesson.demoSpeed = controller.FindProperty("demoSpeed").floatValue;
            if (letter == "A")
            {
                var reward = source.GetComponent<AlphabetCompletionReward>();
                var rewardData = new SerializedObject(reward);
                lesson.rewardPicture = content.Find("AppleReward/Apple")?.GetComponent<UnityEngine.UI.Image>().sprite;
                lesson.rewardWord = "Apple";
                lesson.showAppleFace = true;
                lesson.completionVoice = rewardData.FindProperty("rewardVoice").objectReferenceValue as AudioClip;
                lesson.objectTapVoice = rewardData.FindProperty("appleVoice").objectReferenceValue as AudioClip;
                lesson.successSound = rewardData.FindProperty("successSound").objectReferenceValue as AudioClip;
            }
            return lesson;
        }

        static void Ref(SerializedObject data, string name, UnityEngine.Object value) => data.FindProperty(name).objectReferenceValue = value;
        static void Refs(SerializedObject data, string name, UnityEngine.Object[] values)
        {
            var property = data.FindProperty(name);
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
#endif

