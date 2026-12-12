#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors the saved number board using the existing tracing and reward components.</summary>
    public static class Mode4NumberSetup
    {
        const string Art = "Assets/Mode4/sprites/Numbers/";
        const string LessonPath = "Assets/Mode4/Data/Number_1.asset";

        [MenuItem("WeDraw/Mode4/Create Number One Lesson")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author numbers in Edit Mode.");
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            var roots = scene.GetRootGameObjects();
            var canvas = roots.First(r => r.name == "Canvas GuideMode Drawing Panel").transform;
            var selection = roots.First(r => r.name == "Canvas Alphabet Selection")
                .transform.Find("NumberSelectionPanel").gameObject;
            var lesson = AssetDatabase.LoadAssetAtPath<AlphabetLesson>(LessonPath);
            if (lesson == null) lesson = CreateLesson();
            var existing = canvas.Find("NumberDrawingPanel");
            var board = existing != null ? existing.gameObject
                : UnityEngine.Object.Instantiate(canvas.Find("Mode4DrawingPanel").gameObject, canvas, false);
            if (existing == null) Undo.RegisterCreatedObjectUndo(board, "Create number drawing panel");
            board.name = "NumberDrawingPanel";
            board.SetActive(false);
            var panel = board.GetComponent<AlphabetLessonPanel>();
            var tracing = board.GetComponentInChildren<AlphabetTracingController>(true);
            var graphic = board.GetComponentInChildren<AlphabetTraceGraphic>(true);
            var reward = board.GetComponent<AlphabetCompletionReward>();
            var panelData = new SerializedObject(panel);
            panelData.FindProperty("lessons").arraySize = 1;
            panelData.FindProperty("lessons").GetArrayElementAtIndex(0).objectReferenceValue = lesson;
            panelData.FindProperty("currentLesson").objectReferenceValue = lesson;
            panelData.ApplyModifiedProperties();
            var tracingData = new SerializedObject(tracing);
            tracingData.FindProperty("selectionPanel").objectReferenceValue = selection;
            tracingData.FindProperty("tracingPanel").objectReferenceValue = board;
            tracingData.ApplyModifiedProperties();
            graphic.ApplyLesson(lesson);
            board.transform.Find("Content/LetterTemplate").GetComponent<UnityEngine.UI.Image>().sprite = lesson.letterSprite;
            board.transform.Find("Content/LetterClip").GetComponent<UnityEngine.UI.Image>().sprite = lesson.clipSprite;
            tracing.SetDemoSpeed(lesson.demoSpeed);
            reward.ConfigureLesson(lesson, panel);
            tracing.ResetTracing();
            board.GetComponent<AlphabetBoardLayout>().FitToParent();

            var button = selection.transform.Find("Content/Number1Button").GetComponent<UnityEngine.UI.Button>();
            var entry = button.GetComponent<AlphabetLessonButton>();
            if (entry == null) entry = Undo.AddComponent<AlphabetLessonButton>(button.gameObject);
            var entryData = new SerializedObject(entry);
            entryData.FindProperty("panel").objectReferenceValue = panel;
            entryData.FindProperty("lesson").objectReferenceValue = lesson;
            entryData.ApplyModifiedProperties();
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                if (button.onClick.GetPersistentTarget(i) == entry)
                    UnityEventTools.RemovePersistentListener(button.onClick, i);
            UnityEventTools.AddPersistentListener(button.onClick, entry.OpenLesson);
            foreach (var component in new Component[] { panel, tracing, graphic, reward, button, entry })
                EditorUtility.SetDirty(component);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Selection.activeObject = lesson;
        }

        static AlphabetLesson CreateLesson()
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(Art + "1.jpeg"));
            int width = source.width, size = source.height, offset = (width - size) / 2;
            if (offset < 0) throw new InvalidOperationException("Expected the supplied landscape source.");
            var original = source.GetPixels32();
            var outside = new bool[original.Length];
            var queue = new Queue<int>();
            outside[0] = true;
            queue.Enqueue(0);
            while (queue.Count > 0)
            {
                int index = queue.Dequeue(), x = index % width;
                if (x > 0) Visit(index - 1, original, outside, queue);
                if (x + 1 < width) Visit(index + 1, original, outside, queue);
                if (index >= width) Visit(index - width, original, outside, queue);
                if (index + width < original.Length) Visit(index + width, original, outside, queue);
            }
            var template = new Color32[size * size];
            var mask = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int input = y * width + x + offset, output = y * size + x;
                    template[output] = original[input];
                    mask[output] = new Color32(255, 255, 255,
                        !outside[input] && original[input].r >= 245 ? (byte)255 : (byte)0);
                }
            WriteTexture(Art + "1_Template.png", size, size, template, true, true);
            WriteTexture(Art + "1_TraceMask.png", size, size, mask, true, false);
            const int tile = 768;
            var progress = new Color32[tile * tile * 2];
            var start = new Vector2(.5f, 1288f / 1536f);
            var end = new Vector2(.5f, 248f / 1536f);
            int count = 0;
            for (int y = 0; y < tile; y++)
                for (int x = 0; x < tile; x++)
                {
                    int sourceX = Mathf.Min(size - 1, (int)((x + .5f) * size / tile));
                    int sourceY = Mathf.Min(size - 1, (int)((y + .5f) * size / tile));
                    if (mask[sourceY * size + sourceX].a == 0) continue;
                    int index = y * tile + x;
                    byte amount = (byte)Mathf.RoundToInt(Mathf.Clamp01((start.y - (y + .5f) / tile) / (start.y - end.y)) * 255);
                    progress[index] = new Color32(amount, 255, 255, 255);
                    progress[tile * tile + index] = new Color32(0, 255, 255, 255);
                    count++;
                }
            UnityEngine.Object.DestroyImmediate(source);
            if (count == 0) throw new InvalidOperationException("Empty number fill mask.");
            WriteTexture(Art + "1_StrokeProgress.png", tile, tile * 2, progress, false, false);
            var lesson = ScriptableObject.CreateInstance<AlphabetLesson>();
            lesson.letter = "1";
            lesson.letterSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "1_Template.png");
            lesson.clipSprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "1_TraceMask.png");
            lesson.strokeMasks = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "1_StrokeProgress.png");
            lesson.inkMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Mode4/materials/StrokeProgress.mat");
            lesson.useProgressTexture = true;
            var apple = AssetDatabase.LoadAssetAtPath<AlphabetLesson>("Assets/Mode4/Data/Letter_A.asset");
            lesson.rewardPicture = AssetDatabase.LoadAllAssetsAtPath("Assets/Mode4/sprites/Objects/Apple.png")
                .OfType<Sprite>().OrderByDescending(s => s.rect.width * s.rect.height).First();
            lesson.rewardWord = "Apple";
            lesson.showAppleFace = apple.showAppleFace;
            lesson.inkColor = apple.inkColor;
            lesson.demoSpeed = apple.demoSpeed;
            lesson.strokes = new[] { new AlphabetTraceGraphic.Stroke {
                start = start, end = end, points = new[] { start, end },
                liftBefore = false, instruction = "Trace down"
            } };
            AssetDatabase.CreateAsset(lesson, LessonPath);
            return lesson;
        }

        static void Visit(int index, Color32[] pixels, bool[] outside, Queue<int> queue)
        {
            if (outside[index] || pixels[index].r < 128) return;
            outside[index] = true;
            queue.Enqueue(index);
        }

        static void WriteTexture(string path, int width, int height, Color32[] pixels, bool sprite, bool srgb)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = srgb;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
    }
}
#endif
