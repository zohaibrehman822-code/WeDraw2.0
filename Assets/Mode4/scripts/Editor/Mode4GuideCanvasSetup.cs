#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Moves the existing lesson UI into the user's authored GuideMode Canvas in edit mode.</summary>
    public static class Mode4GuideCanvasSetup
    {
        public const string CanvasName = "Canvas GuideMode Drawing Panel";

        public static GameObject FindBoard(Scene scene)
        {
            var transforms = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
            var configured = transforms.FirstOrDefault(t => t.parent != null && t.parent.name == CanvasName && t.GetComponent<AlphabetLessonPanel>() != null);
            return configured != null ? configured.gameObject : transforms.First(t => t.GetComponent<AlphabetLessonPanel>() != null).gameObject;
        }

        [MenuItem("WeDraw/Mode4/Use GuideMode Drawing Canvas")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Migrate the board in edit mode.");
            var scene = SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity") throw new InvalidOperationException("Open SampleScene2 first.");
            GameObject owner = scene.GetRootGameObjects().First(g => g.name == CanvasName);
            var ownerCanvas = owner.GetComponent<Canvas>();
            var ownerScaler = owner.GetComponent<UnityEngine.UI.CanvasScaler>();
            var target = owner.transform.Find("Mode4DrawingPanel").gameObject;
            if (target.GetComponent<AlphabetLessonPanel>() != null)
            {
                ApplyLayout(target);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                return;
            }
            GameObject source = FindBoard(scene);
            if (source == target) throw new InvalidOperationException("The original configured board was not found.");
            var sourceContent = source.transform.Find("Content");
            var sourceBalloons = source.transform.Find("CelebrationBalloons");
            var background = target.transform.Find("BG").GetComponent<UnityEngine.UI.Image>();
            var clouds = target.transform.Cast<Transform>().Where(t => t != background.transform && t.GetComponent<UnityEngine.UI.Image>() != null).ToArray();
            if (clouds.Length != 2) throw new InvalidOperationException("Expected the two existing cloud/decorative images.");
            float ratio = Mathf.Min(1600f / ownerScaler.referenceResolution.x, 900f / ownerScaler.referenceResolution.y);
            var cloudSizes = clouds.Select(t => ((RectTransform)t).rect.size * ratio).ToArray();
            var left = clouds.Select(t => ((RectTransform)t).anchoredPosition.x < 0f).ToArray();

            source.SetActive(false);
            target.SetActive(false);
            var sourceComponents = source.GetComponents<Component>();
            var map = new Dictionary<UnityEngine.Object, UnityEngine.Object>
            {
                { source, target }, { source.transform, target.transform }
            };
            Type[] movedTypes = { typeof(AlphabetCompletionReward), typeof(AlphabetLessonPanel), typeof(AlphabetBoardLayout), typeof(AlphabetBalloonCelebration) };
            foreach (Type type in movedTypes)
            {
                Component original = source.GetComponent(type);
                if (original == null) throw new InvalidOperationException("Missing source component " + type.Name);
                Component destination = target.AddComponent(type);
                EditorUtility.CopySerialized(original, destination);
                if (destination.gameObject != target) throw new InvalidOperationException("Component copy changed its owner.");
                map.Add(original, destination);
            }
            map.Add(source.GetComponent<Canvas>(), ownerCanvas);
            map.Add(source.GetComponent<UnityEngine.UI.CanvasScaler>(), ownerScaler);
            map.Add(source.GetComponent<UnityEngine.UI.GraphicRaycaster>(), owner.GetComponent<UnityEngine.UI.GraphicRaycaster>());
            map.Add(source.GetComponent<CanvasRenderer>(), target.GetComponent<CanvasRenderer>());
            map.Add(source.GetComponent<UnityEngine.UI.Image>(), target.GetComponent<UnityEngine.UI.Image>());
            Transform oldBackground = source.transform.Find("Background");
            map.Add(oldBackground.gameObject, background.gameObject);
            map.Add(oldBackground, background.transform);
            map.Add(oldBackground.GetComponent<UnityEngine.UI.Image>(), background);
            sourceContent.SetParent(target.transform, false);
            sourceBalloons.SetParent(target.transform, false);

            // Rewire original buttons/controllers, including references on the copied components.
            var oldObjects = new HashSet<UnityEngine.Object>(source.GetComponentsInChildren<Component>(true).Cast<UnityEngine.Object>());
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null || oldObjects.Contains(component)) continue;
                    var serialized = new SerializedObject(component);
                    var property = serialized.GetIterator();
                    bool changed = false;
                    while (property.Next(true))
                    {
                        if (property.propertyType != SerializedPropertyType.ObjectReference || IsOwnershipProperty(property.propertyPath)) continue;
                        UnityEngine.Object replacement;
                        if (property.objectReferenceValue != null && map.TryGetValue(property.objectReferenceValue, out replacement))
                        {
                            property.objectReferenceValue = replacement;
                            changed = true;
                        }
                    }
                    if (changed) serialized.ApplyModifiedPropertiesWithoutUndo();
                }

            for (int i = 0; i < clouds.Length; i++)
            {
                var rect = (RectTransform)clouds[i];
                rect.name = left[i] ? "LeftCloud" : "RightCloud";
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(left[i] ? 0f : 1f, 0f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = cloudSizes[i];
                rect.localScale = Vector3.one;
                var image = rect.GetComponent<UnityEngine.UI.Image>();
                image.preserveAspect = true;
                image.raycastTarget = false;
            }
            // The user's artwork replaces the old viewport background/decorations.
            var duplicatePaint = sourceContent.Find("YellowSplash");
            if (duplicatePaint != null) duplicatePaint.gameObject.SetActive(false);
            ApplyLayout(target);

            var obsolete = new HashSet<UnityEngine.Object>(source.GetComponentsInChildren<Component>(true).Cast<UnityEngine.Object>());
            foreach (Transform child in source.GetComponentsInChildren<Transform>(true)) obsolete.Add(child.gameObject);
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Component component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null || obsolete.Contains(component)) continue;
                    var property = new SerializedObject(component).GetIterator();
                    while (property.Next(true))
                        if (property.propertyType == SerializedPropertyType.ObjectReference && !IsOwnershipProperty(property.propertyPath) && property.objectReferenceValue != null && obsolete.Contains(property.objectReferenceValue))
                            throw new InvalidOperationException("Unmigrated reference: " + component.name + "." + property.propertyPath);
                }
            UnityEngine.Object.DestroyImmediate(source);
            target.GetComponentInChildren<AlphabetTracingController>(true).ResetTracing();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeGameObject = target;
        }

        public static void ApplyLayout(GameObject board)
        {
            if (board.transform.parent == null || board.transform.parent.name != CanvasName) return;
            var owner = board.transform.parent.GetComponent<Canvas>();
            var main = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == "Canvas");
            var mainCanvas = main != null ? main.GetComponent<Canvas>() : null;
            owner.sortingOrder = Mathf.Max(owner.sortingOrder, mainCanvas != null ? mainCanvas.sortingOrder + 100 : 100);
            var rect = (RectTransform)board.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(1600, 900);
            var rootImage = board.GetComponent<UnityEngine.UI.Image>();
            rootImage.sprite = null;
            rootImage.color = new Color32(105, 180, 226, 255);
            var background = board.transform.Find("BG").GetComponent<UnityEngine.UI.Image>();
            background.rectTransform.anchorMin = background.rectTransform.anchorMax = background.rectTransform.pivot = Vector2.one * 0.5f;
            background.rectTransform.anchoredPosition = Vector2.zero;
            background.preserveAspect = true;
            background.raycastTarget = false;
            var fitter = background.GetComponent<UnityEngine.UI.AspectRatioFitter>();
            if (fitter != null) fitter.enabled = false;
            var data = new SerializedObject(board.GetComponent<AlphabetBoardLayout>());
            data.FindProperty("background").objectReferenceValue = background;
            data.ApplyModifiedPropertiesWithoutUndo();
            board.GetComponent<AlphabetBoardLayout>().FitToParent();
            background.transform.SetAsFirstSibling();
            board.transform.Find("Content").SetAsLastSibling();
            board.transform.Find("CelebrationBalloons").SetAsLastSibling();
            foreach (var image in board.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            {
                if (image.sprite == null) continue;
                if (image.sprite.name == "RoundedPanel") image.type = UnityEngine.UI.Image.Type.Sliced;
                else if (image.sprite.name != "Circle") image.preserveAspect = true;
            }
        }

        static bool IsOwnershipProperty(string path)
        {
            return path == "m_GameObject" || path == "m_Father" || path == "m_Script" ||
                path.StartsWith("m_Children.") || path.StartsWith("m_Prefab") || path == "m_CorrespondingSourceObject";
        }
    }
}
#endif
