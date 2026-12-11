#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors B/C screens and their selection buttons before play.</summary>
    public static class Mode4AlphabetSetup
    {
        const string Folder = "Assets/Mode4/sprites/Alphabets/";

        [MenuItem("WeDraw/Mode4/Create or Update B and C")]
        public static void Build()
        {
            if (Mode4SharedPanelSetup.IsConfigured)
            {
                Mode4SharedPanelSetup.Build();
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Author the letters in edit mode.");
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != "Assets/Scenes/SampleScene2.unity")
                throw new System.InvalidOperationException("Open SampleScene2.");
            GameObject original = scene.GetRootGameObjects().First(g => g.name == "Mode4DrawingPanel");
            Transform selection = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true))
                .First(t => t.name == "AlphabetSelectionPanel");
            ConfigureSelection(selection);
            Shader shader = Shader.Find("WeDraw/Alphabet Stroke Progress");
            if (shader == null) throw new System.InvalidOperationException("The stroke-progress shader is unavailable.");
            const string materialPath = "Assets/Mode4/materials/StrokeProgress.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, materialPath);
            }

            foreach (string letter in new[] { "B", "C" })
            {
                Vector2[][] paths = CreatePaths(letter);
                Sprite template = CenteredSprite(letter);
                Sprite clip = CreateMasks(letter, paths, out Texture2D progressTexture);
                string name = "Mode4DrawingPanel" + letter;
                GameObject root = scene.GetRootGameObjects().FirstOrDefault(g => g.name == name);
                if (root == null) { root = Object.Instantiate(original); root.name = name; }
                root.SetActive(false);
                root.transform.Find("Content/LetterTemplate").GetComponent<Image>().sprite = template;
                root.transform.Find("Content/LetterClip").GetComponent<Image>().sprite = clip;
                AlphabetTraceGraphic graphic = root.GetComponentInChildren<AlphabetTraceGraphic>(true);
                AlphabetTracingController controller = root.GetComponentInChildren<AlphabetTracingController>(true);
                var data = new SerializedObject(graphic);
                data.FindProperty("letter").stringValue = letter;
                data.FindProperty("useAuthoredStrokeRules").boolValue = true;
                data.FindProperty("useProgressTexture").boolValue = true;
                data.FindProperty("strokeMasks").objectReferenceValue = progressTexture;
                SerializedProperty strokes = data.FindProperty("strokes");
                strokes.arraySize = paths.Length;
                for (int index = 0; index < paths.Length; index++)
                {
                    SerializedProperty stroke = strokes.GetArrayElementAtIndex(index);
                    stroke.FindPropertyRelative("start").vector2Value = paths[index][0];
                    stroke.FindPropertyRelative("end").vector2Value = paths[index][paths[index].Length - 1];
                    stroke.FindPropertyRelative("liftBefore").boolValue = letter == "B" && index == 1;
                    stroke.FindPropertyRelative("instruction").stringValue = letter == "C" ? "Follow the curve"
                        : index == 0 ? "Trace down" : index == 1 ? "Trace the top curve" : "Trace the bottom curve";
                    SerializedProperty points = stroke.FindPropertyRelative("points");
                    points.arraySize = paths[index].Length;
                    for (int p = 0; p < paths[index].Length; p++) points.GetArrayElementAtIndex(p).vector2Value = paths[index][p];
                }
                data.ApplyModifiedPropertiesWithoutUndo();
                graphic.material = material;

                var controls = new SerializedObject(controller);
                controls.FindProperty("tracingPanel").objectReferenceValue = root;
                controls.FindProperty("selectionPanel").objectReferenceValue = selection.gameObject;
                SerializedProperty indicators = controls.FindProperty("strokeIndicators");
                indicators.arraySize = paths.Length;
                for (int i = 0; i < 3; i++)
                {
                    Transform indicator = root.transform.Find("Content/Stroke" + (i + 1));
                    indicator.gameObject.SetActive(i < paths.Length);
                    if (i < paths.Length)
                    {
                        ((RectTransform)indicator).anchoredPosition = new Vector2((i - (paths.Length - 1) * 0.5f) * 32, -337);
                        indicators.GetArrayElementAtIndex(i).objectReferenceValue = indicator.GetComponent<Image>();
                    }
                }
                controls.ApplyModifiedPropertiesWithoutUndo();
                controller.ResetTracing();
                Button button = selection.Find(letter + "-Button").GetComponent<Button>();
                for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                    UnityEventTools.RemovePersistentListener(button.onClick, i);
                UnityEventTools.AddPersistentListener(button.onClick, controller.Open);
                button.interactable = true;
                EditorUtility.SetDirty(button);
                EditorUtility.SetDirty(graphic);
                EditorUtility.SetDirty(controller);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        static void ConfigureSelection(Transform selection)
        {
            Image background = selection.GetComponent<Image>();
            background.sprite = null;
            background.color = new Color32(105, 180, 226, 255);
            Transform title = selection.Find("Tittle");
            if (title != null)
            {
                TMP_Text text = title.GetComponent<TMP_Text>();
                text.text = "Choose a letter";
                text.color = new Color32(30, 75, 73, 255);
                text.fontSize = 42;
                text.fontStyle = FontStyles.Bold;
            }
            Button source = selection.Find("B-Button").GetComponent<Button>();
            if (selection.Find("C-Button") == null)
            {
                GameObject button = Object.Instantiate(source.gameObject, selection);
                button.name = "C-Button";
            }
            Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mode4/sprites/RoundedPanel.png");
            for (int i = 0; i < 3; i++)
            {
                Button button = selection.Find(((char)('A' + i)) + "-Button").GetComponent<Button>();
                RectTransform rect = (RectTransform)button.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2((i - 1) * 185f, 0);
                rect.sizeDelta = new Vector2(150, 140);
                button.image.sprite = rounded;
                button.image.type = Image.Type.Sliced;
                button.image.color = new Color32(253, 250, 239, 255);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                label.text = ((char)('A' + i)).ToString();
                label.fontSize = 72;
                label.fontStyle = FontStyles.Bold;
                label.color = new Color32(30, 75, 73, 255);
                label.alignment = TextAlignmentOptions.Center;
                button.interactable = true;
                EditorUtility.SetDirty(button);
            }
        }

        static Vector2 Normalize(Vector2 point)
        {
            return new Vector2((point.x - 608f) / 1536f, 1f - point.y / 1536f);
        }

        internal static Vector2[][] CreatePaths(string letter)
        {
            if (letter == "S")
            {
                var curve = new List<Vector2> { new Vector2(1710, 425) };
                AppendCurve(curve, new Vector2(1680, 125), new Vector2(1080, 100), new Vector2(1040, 440));
                AppendCurve(curve, new Vector2(1000, 680), new Vector2(1190, 680), new Vector2(1380, 740));
                AppendCurve(curve, new Vector2(1610, 800), new Vector2(1740, 830), new Vector2(1740, 1055));
                AppendCurve(curve, new Vector2(1740, 1410), new Vector2(1090, 1450), new Vector2(1005, 1075));
                return new[] { curve.Select(Normalize).ToArray() };
            }
            if (letter == "T")
                return new[] {
                    new[] { Normalize(new Vector2(1376, 272)), Normalize(new Vector2(1376, 1315)) },
                    new[] { Normalize(new Vector2(978, 272)), Normalize(new Vector2(1795, 272)) }
                };
            if (letter == "U")
            {
                var curve = new List<Vector2> { new Vector2(1018, 285), new Vector2(1018, 880) };
                AppendCurve(curve, new Vector2(1018, 1130), new Vector2(1120, 1260), new Vector2(1376, 1260));
                AppendCurve(curve, new Vector2(1640, 1260), new Vector2(1734, 1130), new Vector2(1734, 880));
                curve.Add(new Vector2(1734, 285));
                return new[] { curve.Select(Normalize).ToArray() };
            }
            if (letter == "V")
                return new[] { new[] { Normalize(new Vector2(960, 275)), Normalize(new Vector2(1376, 1290)), Normalize(new Vector2(1796, 275)) } };
            if (letter == "W")
                return new[] { new[] {
                    new Vector2(625, 267), new Vector2(983, 1290), new Vector2(1376, 267), new Vector2(1770, 1290), new Vector2(2129, 267)
                }.Select(v => new Vector2((v.x - 352f) / 2048f, 1f - (v.y + 256f) / 2048f)).ToArray() };
            if (letter == "X")
                return new[] {
                    new[] { Normalize(new Vector2(1010, 270)), Normalize(new Vector2(1750, 1280)) },
                    new[] { Normalize(new Vector2(1740, 270)), Normalize(new Vector2(978, 1280)) }
                };
            if (letter == "Y")
                return new[] {
                    new[] { Normalize(new Vector2(1010, 268)), Normalize(new Vector2(1376, 820)) },
                    new[] { Normalize(new Vector2(1742, 268)), Normalize(new Vector2(1376, 820)), Normalize(new Vector2(1376, 1280)) }
                };
            if (letter == "Z")
                return new[] { new[] {
                    Normalize(new Vector2(1045, 292)), Normalize(new Vector2(1730, 292)), Normalize(new Vector2(1015, 1245)), Normalize(new Vector2(1780, 1245))
                } };
            if (letter == "M")
                return new[] {
                    new[] { Normalize(new Vector2(918, 275)), Normalize(new Vector2(918, 1250)) },
                    new[] { Normalize(new Vector2(918, 275)), Normalize(new Vector2(1376, 984)), Normalize(new Vector2(1834, 275)), Normalize(new Vector2(1834, 1250)) }
                };
            if (letter == "N")
                return new[] {
                    new[] { Normalize(new Vector2(960, 265)), Normalize(new Vector2(960, 1280)) },
                    new[] { Normalize(new Vector2(960, 265)), Normalize(new Vector2(1792, 1280)), Normalize(new Vector2(1792, 265)) }
                };
            if (letter == "O" || letter == "Q")
            {
                var oval = new List<Vector2>();
                float radiusX = letter == "O" ? 590f : 482f;
                float radiusY = letter == "O" ? 600f : 494f;
                for (int i = 0; i <= 160; i++)
                {
                    float angle = (90f + i * 360f / 160f) * Mathf.Deg2Rad;
                    oval.Add(Normalize(new Vector2(1376f + radiusX * Mathf.Cos(angle), 760f - radiusY * Mathf.Sin(angle))));
                }
                oval[oval.Count - 1] = oval[0];
                if (letter == "O") return new[] { oval.ToArray() };
                var tail = new List<Vector2> { new Vector2(1415, 995) };
                AppendCurve(tail, new Vector2(1580, 1055), new Vector2(1720, 1240), new Vector2(1890, 1315));
                return new[] { oval.ToArray(), tail.Select(Normalize).ToArray() };
            }
            if (letter == "P" || letter == "R")
            {
                bool isP = letter == "P";
                float stem = isP ? 1059 : 990;
                float topY = isP ? 270 : 250;
                float middleY = isP ? 820 : 804;
                var bowl = new List<Vector2> { new Vector2(stem, topY), new Vector2(1360, topY) };
                AppendCurve(bowl, new Vector2(isP ? 1795 : 1830, topY), new Vector2(isP ? 1810 : 1840, middleY), new Vector2(1360, middleY));
                bowl.Add(new Vector2(stem, middleY));
                var strokes = new List<Vector2[]> {
                    new[] { Normalize(new Vector2(stem, topY)), Normalize(new Vector2(stem, isP ? 1280 : 1310)) },
                    bowl.Select(Normalize).ToArray()
                };
                if (!isP) strokes.Add(new[] { Normalize(new Vector2(1390, 850)), Normalize(new Vector2(1760, 1310)) });
                return strokes.ToArray();
            }
            if (letter == "J")
            {
                var hook = new List<Vector2> { new Vector2(1600, 255), new Vector2(1600, 965) };
                AppendCurve(hook, new Vector2(1600, 1190), new Vector2(1500, 1288), new Vector2(1330, 1288));
                AppendCurve(hook, new Vector2(1130, 1288), new Vector2(1075, 1160), new Vector2(1075, 990));
                return new[] {
                    hook.Select(Normalize).ToArray(),
                    new[] { Normalize(new Vector2(1315, 255)), Normalize(new Vector2(1810, 255)) }
                };
            }
            if (letter == "K")
                return new[] {
                    new[] { Normalize(new Vector2(1026, 265)), Normalize(new Vector2(1026, 1290)) },
                    new[] { Normalize(new Vector2(1715, 275)), Normalize(new Vector2(1140, 880)) },
                    new[] { Normalize(new Vector2(1385, 750)), Normalize(new Vector2(1725, 1290)) }
                };
            if (letter == "L")
                return new[] { new[] {
                    Normalize(new Vector2(1154, 287)), Normalize(new Vector2(1154, 1242)),
                    Normalize(new Vector2(1634, 1242))
                } };
            if (letter == "G")
            {
                var curve = new List<Vector2> { new Vector2(1770, 400) };
                AppendCurve(curve, new Vector2(1650, 220), new Vector2(1370, 170), new Vector2(1180, 285));
                AppendCurve(curve, new Vector2(1010, 365), new Vector2(950, 545), new Vector2(950, 770));
                AppendCurve(curve, new Vector2(950, 1080), new Vector2(1110, 1310), new Vector2(1376, 1310));
                AppendCurve(curve, new Vector2(1660, 1310), new Vector2(1800, 1100), new Vector2(1800, 770));
                curve.Add(new Vector2(1465, 770));
                return new[] { curve.Select(Normalize).ToArray() };
            }
            if (letter == "H")
                return new[] {
                    new[] { Normalize(new Vector2(934, 235)), Normalize(new Vector2(934, 1310)) },
                    new[] { Normalize(new Vector2(1818, 235)), Normalize(new Vector2(1818, 1310)) },
                    new[] { Normalize(new Vector2(934, 768)), Normalize(new Vector2(1818, 768)) }
                };
            if (letter == "I")
                return new[] {
                    new[] { Normalize(new Vector2(1376, 262)), Normalize(new Vector2(1376, 1260)) },
                    new[] { Normalize(new Vector2(1090, 262)), Normalize(new Vector2(1660, 262)) },
                    new[] { Normalize(new Vector2(1090, 1260)), Normalize(new Vector2(1660, 1260)) }
                };
            if (letter == "D")
            {
                var curve = new List<Vector2> { new Vector2(956, 234), new Vector2(1290, 234) };
                AppendCurve(curve, new Vector2(1680, 234), new Vector2(1800, 420), new Vector2(1800, 770));
                AppendCurve(curve, new Vector2(1800, 1120), new Vector2(1680, 1307), new Vector2(1290, 1307));
                curve.Add(new Vector2(956, 1307));
                return new[] {
                    new[] { Normalize(new Vector2(956, 234)), Normalize(new Vector2(956, 1307)) },
                    curve.Select(Normalize).ToArray()
                };
            }
            if (letter == "E" || letter == "F")
            {
                float x = letter == "E" ? 1095 : 1104;
                float topY = letter == "E" ? 294 : 290;
                float middle = letter == "E" ? 763 : 777;
                float bottomY = letter == "E" ? 1240 : 1250;
                var bars = new List<Vector2[]> {
                    new[] { Normalize(new Vector2(x, topY)), Normalize(new Vector2(x, bottomY)) },
                    new[] { Normalize(new Vector2(x, topY)), Normalize(new Vector2(1687, topY)) },
                    new[] { Normalize(new Vector2(x, middle)), Normalize(new Vector2(1635, middle)) }
                };
                if (letter == "E") bars.Add(new[] { Normalize(new Vector2(x, bottomY)), Normalize(new Vector2(1687, bottomY)) });
                return bars.ToArray();
            }
            if (letter == "C")
            {
                var points = new List<Vector2>();
                for (int i = 0; i <= 90; i++)
                {
                    float angle = Mathf.Lerp(28f, 335f, i / 90f) * Mathf.Deg2Rad;
                    points.Add(Normalize(new Vector2(1400f + 425f * Mathf.Cos(angle), 770f - 520f * Mathf.Sin(angle))));
                }
                return new[] { points.ToArray() };
            }
            var top = new List<Vector2> { new Vector2(1022, 216), new Vector2(1340, 216) };
            AppendCurve(top, new Vector2(1800, 216), new Vector2(1825, 768), new Vector2(1340, 768));
            top.Add(new Vector2(1022, 768));
            var bottom = new List<Vector2> { new Vector2(1022, 768), new Vector2(1340, 768) };
            AppendCurve(bottom, new Vector2(1850, 768), new Vector2(1880, 1342), new Vector2(1340, 1342));
            bottom.Add(new Vector2(1022, 1342));
            return new[]
            {
                new[] { Normalize(new Vector2(1022, 216)), Normalize(new Vector2(1022, 1342)) },
                top.Select(Normalize).ToArray(),
                bottom.Select(Normalize).ToArray()
            };
        }

        static void AppendCurve(List<Vector2> points, Vector2 control1, Vector2 control2, Vector2 end)
        {
            Vector2 start = points[points.Count - 1];
            for (int i = 1; i <= 48; i++)
            {
                float t = i / 48f;
                float u = 1f - t;
                points.Add(u * u * u * start + 3f * u * u * t * control1 + 3f * u * t * t * control2 + t * t * t * end);
            }
        }

        internal static Sprite CenteredSprite(string letter)
        {
            string path = Folder + letter + "_Centered.asset";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null) return sprite;
            Texture2D source = letter == "W" ? WideTemplate() : AssetDatabase.LoadAssetAtPath<Texture2D>(SourcePath(letter));
            sprite = Sprite.Create(source, new Rect((source.width - source.height) * 0.5f, 0, source.height, source.height),
                new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            sprite.name = letter + "_Centered";
            AssetDatabase.CreateAsset(sprite, path);
            return sprite;
        }

        internal static Sprite CreateMasks(string letter, Vector2[][] paths, out Texture2D atlas)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(SourcePath(letter)));
            Color32[] pixels = source.GetPixels32();
            int width = source.width;
            int height = source.height;
            int size = letter == "W" ? 2048 : height;
            int verticalPadding = (size - height) / 2;
            var outside = new bool[pixels.Length];
            Flood(pixels, width, height, 0, outside);
            if (letter == "B")
            {
                Flood(pixels, width, size, (size - 490) * width + 1350, outside);
                Flood(pixels, width, size, (size - 1060) * width + 1350, outside);
            }
            if (letter == "D") Flood(pixels, width, size, (size - 770) * width + 1400, outside);
            if (letter == "O" || letter == "Q") Flood(pixels, width, size, (size - 700) * width + 1376, outside);
            if (letter == "P" || letter == "R") Flood(pixels, width, size, (size - 530) * width + 1340, outside);
            int offset = (width - size) / 2;
            var mask = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int sourceY = y - verticalPadding;
                    if (sourceY < 0 || sourceY >= height) continue;
                    int sourceIndex = sourceY * width + x + offset;
                    byte alpha = outside[sourceIndex] || pixels[sourceIndex].r < 245 ? (byte)0 : (byte)255;
                    mask[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            var maskTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            maskTexture.SetPixels32(mask);
            maskTexture.Apply();
            string maskPath = Folder + letter + "_TraceMask.png";
            File.WriteAllBytes(maskPath, maskTexture.EncodeToPNG());
            Object.DestroyImmediate(maskTexture);
            Object.DestroyImmediate(source);
            Import(maskPath, true);

            const int tileSize = 768;
            int tileArea = tileSize * tileSize;
            var atlasPixels = new Color32[tileArea * (paths.Length + 1)];
            for (int y = 0; y < tileSize; y++)
            {
                int sourceY = Mathf.Min(size - 1, (int)((y + 0.5f) * size / tileSize));
                for (int x = 0; x < tileSize; x++)
                {
                    int sourceX = Mathf.Min(size - 1, (int)((x + 0.5f) * size / tileSize));
                    Color32 pixel = mask[sourceY * size + sourceX];
                    if (pixel.a == 0) continue;
                    int owner = 0;
                    if (letter == "B" && sourceX + offset > 1151) owner = size - 1 - sourceY < 768 ? 1 : 2;
                    // Keep the stem's ink out of the untraced bars/curve at each junction.
                    if (letter == "D" && sourceX + offset > 1108) owner = 1;
                    if ((letter == "E" || letter == "F") && sourceX + offset > (letter == "E" ? 1218 : 1240))
                    {
                        float imageY = size - 1 - sourceY;
                        owner = imageY < 530 ? 1 : letter == "E" && imageY > 1000 ? 3 : 2;
                    }
                    if (letter == "H") owner = sourceX + offset < 1093 ? 0 : sourceX + offset > 1660 ? 1 : 2;
                    if (letter == "I")
                    {
                        int imageY = size - 1 - sourceY;
                        owner = imageY < 370 ? 1 : imageY > 1150 ? 2 : 0;
                    }
                    if (letter == "J") owner = size - 1 - sourceY < 370 ? 1 : 0;
                    if (letter == "M" && sourceX + offset > 1032) owner = 1;
                    if (letter == "N" && sourceX + offset > 1074) owner = 1;
                    if (letter == "P" && sourceX + offset > 1187) owner = 1;
                    if (letter == "T") owner = size - 1 - sourceY < 397 ? 1 : 0;
                    Vector2 point = new Vector2((x + 0.5f) / tileSize, (y + 0.5f) / tileSize);
                    if (letter == "K" && sourceX + offset > 1155)
                        owner = DistanceToStraightStrokeSquared(paths[1], point) <= DistanceToStraightStrokeSquared(paths[2], point) ? 1 : 2;
                    if (letter == "Q") owner = DistanceToStrokeSquared(paths[1], point) < DistanceToStrokeSquared(paths[0], point) ? 1 : 0;
                    if (letter == "R" && sourceX + offset > 1117)
                        owner = DistanceToStrokeSquared(paths[2], point) < DistanceToStrokeSquared(paths[1], point) ? 2 : 1;
                    if (letter == "X" || letter == "Y")
                        owner = DistanceToStrokeSquared(paths[1], point) < DistanceToStrokeSquared(paths[0], point) ? 1 : 0;
                    byte progress = (byte)Mathf.RoundToInt(Project(paths[owner], point) * 255f);
                    atlasPixels[owner * tileArea + y * tileSize + x] = new Color32(progress, 255, 255, 255);
                    atlasPixels[paths.Length * tileArea + y * tileSize + x] = new Color32(0, 255, 255, 255);
                }
            }
            var result = new Texture2D(tileSize, tileSize * (paths.Length + 1), TextureFormat.RGBA32, false);
            result.SetPixels32(atlasPixels);
            result.Apply();
            string atlasPath = Folder + letter + "_StrokeProgress.png";
            File.WriteAllBytes(atlasPath, result.EncodeToPNG());
            Object.DestroyImmediate(result);
            Import(atlasPath, false);
            atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(atlasPath);
            return AssetDatabase.LoadAssetAtPath<Sprite>(maskPath);
        }

        static string SourcePath(string letter) => Folder + (letter == "Y" ? "y" : letter) +
            (letter == "Z" ? "  (Uppercase)" : " (Uppercase)") + (letter == "M" ? " (1)" : "") + ".jpeg";

        static Texture2D WideTemplate()
        {
            // W is wider than the usual height-based crop. Pad it uniformly instead of clipping/stretching it.
            string path = Folder + "W_Template.png";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(SourcePath("W")));
            const int size = 2048;
            var pixels = Enumerable.Repeat(new Color32(255, 255, 255, 255), size * size).ToArray();
            var original = source.GetPixels32();
            int offset = (source.width - size) / 2;
            int padding = (size - source.height) / 2;
            for (int y = 0; y < source.height; y++)
                System.Array.Copy(original, y * source.width + offset, pixels, (y + padding) * size, size);
            var result = new Texture2D(size, size, TextureFormat.RGBA32, false);
            result.SetPixels32(pixels);
            result.Apply();
            File.WriteAllBytes(path, result.EncodeToPNG());
            Object.DestroyImmediate(result);
            Object.DestroyImmediate(source);
            Import(path, true);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static float DistanceToStrokeSquared(Vector2[] path, Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 1; i < path.Length; i++)
            {
                Vector2 direction = path[i] - path[i - 1];
                float amount = Mathf.Clamp01(Vector2.Dot(point - path[i - 1], direction) / direction.sqrMagnitude);
                best = Mathf.Min(best, (point - path[i - 1] - amount * direction).sqrMagnitude);
            }
            return best;
        }

        static float DistanceToStraightStrokeSquared(Vector2[] path, Vector2 point)
        {
            Vector2 direction = path[1] - path[0];
            float amount = Mathf.Clamp01(Vector2.Dot(point - path[0], direction) / direction.sqrMagnitude);
            return (point - path[0] - amount * direction).sqrMagnitude;
        }

        static float Project(Vector2[] path, Vector2 point)
        {
            float total = 0f;
            float arc = 0f;
            float best = float.MaxValue;
            for (int i = 1; i < path.Length; i++)
            {
                Vector2 direction = path[i] - path[i - 1];
                float length = direction.magnitude;
                float t = Mathf.Clamp01(Vector2.Dot(point - path[i - 1], direction) / direction.sqrMagnitude);
                float squared = (point - path[i - 1] - t * direction).sqrMagnitude;
                if (squared < best) { best = squared; arc = total + t * length; }
                total += length;
            }
            return total > 0 ? arc / total : 0;
        }

        static void Import(string path, bool sprite)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = false;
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

        static void Flood(Color32[] pixels, int width, int height, int seed, bool[] visited)
        {
            var queue = new Queue<int>();
            Add(seed, pixels, visited, queue);
            while (queue.Count > 0)
            {
                int index = queue.Dequeue();
                int x = index % width;
                if (x > 0) Add(index - 1, pixels, visited, queue);
                if (x < width - 1) Add(index + 1, pixels, visited, queue);
                if (index >= width) Add(index - width, pixels, visited, queue);
                if (index < width * (height - 1)) Add(index + width, pixels, visited, queue);
            }
        }

        static void Add(int index, Color32[] pixels, bool[] visited, Queue<int> queue)
        {
            if (visited[index] || pixels[index].r < 128) return;
            visited[index] = true;
            queue.Enqueue(index);
        }
    }
}
#endif

