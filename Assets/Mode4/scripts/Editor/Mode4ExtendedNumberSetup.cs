#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WeDraw.Mode4.Editor
{
    /// <summary>Authors number lessons from supplied sprites; preserves existing Inspector edits.</summary>
    public static class Mode4ExtendedNumberSetup
    {
        const string Art = "Assets/Mode4/sprites/Numbers/";

        [MenuItem("WeDraw/Mode4/Create or Update Numbers 2 through 5")]
        public static void Build()
        {
            BuildLessons(2, new[] { "Ducks", "Balls", "Fish", "Kites" },
                new[] { "Duck.png", "Ball.png", "Fish.png", "Kite.png" });
        }

        [MenuItem("WeDraw/Mode4/Create or Update Numbers 6 through 10")]
        public static void BuildSixToTen()
        {
            BuildLessons(6, new[] { "Cats", "Mushrooms", "Parrots", "Yoyos", "Eggs" },
                new[] { "Cat.png", "Mushroom.png", "Parrot.png", "Yoyo.png", "Egg.jpeg" });
        }

        static void BuildLessons(int first, string[] words, string[] pictures)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Author numbers in Edit Mode.");
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Scenes/SampleScene2.unity")
                throw new InvalidOperationException("Open SampleScene2 first.");
            for (int number = first; number < first + words.Length; number++)
            {
                string path = "Assets/Mode4/Data/Number_" + number + ".asset";
                if (AssetDatabase.LoadAssetAtPath<AlphabetLesson>(path) != null) continue;
                var paths = Paths(number);
                Texture2D progress;
                Sprite template;
                var clip = CreateArtwork(number, paths, out template, out progress);
                var lesson = ScriptableObject.CreateInstance<AlphabetLesson>();
                lesson.letter = number.ToString();
                lesson.letterSprite = template;
                lesson.clipSprite = clip;
                lesson.strokeMasks = progress;
                lesson.useProgressTexture = true;
                lesson.inkMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Mode4/materials/StrokeProgress.mat");
                lesson.rewardWord = words[number - first];
                lesson.rewardPicture = AssetDatabase.LoadAllAssetsAtPath("Assets/Mode4/sprites/Objects/" + pictures[number - first])
                    .OfType<Sprite>().OrderByDescending(s => s.rect.width * s.rect.height).First();
                var one = AssetDatabase.LoadAssetAtPath<AlphabetLesson>("Assets/Mode4/Data/Number_1.asset");
                lesson.inkColor = one.inkColor;
                lesson.demoSpeed = one.demoSpeed;
                lesson.strokes = paths.Select((p, i) => new AlphabetTraceGraphic.Stroke {
                    start = p[0], end = p[p.Length - 1], points = p,
                    liftBefore = i > 0 && (number == 4 || number == 5 || number == 10),
                    instruction = number == 4 ? (i == 0 ? "Down, then across" : "Trace down")
                        : number == 5 ? (i == 0 ? "Down, then around" : "Trace across")
                        : number == 7 ? "Across, then down"
                        : number == 8 ? "Follow the loops"
                        : number == 10 ? (i == 0 ? "Up, then down" : "Go all the way around") : "Follow the curve"
                }).ToArray();
                AssetDatabase.CreateAsset(lesson, path);
            }
            AssetDatabase.SaveAssets();
            Mode4NumberSetup.Build();
        }

        static Vector2[][] Paths(int n)
        {
            if (n >= 6) return LaterPaths(n);
            var first = new List<Vector2>();
            if (n == 2)
            {
                first.Add(new Vector2(1057, 510));
                Curve(first, new Vector2(1070, 165), new Vector2(1630, 160), new Vector2(1680, 440));
                Curve(first, new Vector2(1800, 770), new Vector2(1240, 930), new Vector2(1060, 1278));
                first.Add(new Vector2(1728, 1278));
            }
            else if (n == 3)
            {
                first.Add(new Vector2(1114, 427));
                Curve(first, new Vector2(1200, 160), new Vector2(1580, 170), new Vector2(1618, 435));
                Curve(first, new Vector2(1665, 620), new Vector2(1530, 735), new Vector2(1345, 762));
                Curve(first, new Vector2(1710, 775), new Vector2(1740, 1280), new Vector2(1400, 1290));
                Curve(first, new Vector2(1250, 1330), new Vector2(1140, 1250), new Vector2(1095, 1105));
            }
            else if (n == 4)
            {
                first.AddRange(new[] { new Vector2(1480, 310), new Vector2(1045, 982), new Vector2(1710, 982) });
                return new[] { Normalize(first), Normalize(new[] { new Vector2(1552, 380), new Vector2(1552, 1248) }) };
            }
            else
            {
                first.AddRange(new[] { new Vector2(1165, 285), new Vector2(1088, 780) });
                Curve(first, new Vector2(1410, 530), new Vector2(1690, 690), new Vector2(1680, 1030));
                Curve(first, new Vector2(1670, 1380), new Vector2(1190, 1430), new Vector2(1060, 1090));
                return new[] { Normalize(first), Normalize(new[] { new Vector2(1165, 279), new Vector2(1675, 279) }) };
            }
            return new[] { Normalize(first) };
        }

        static Vector2[][] LaterPaths(int n)
        {
            var a = new List<Vector2>();
            var b = new List<Vector2>();
            if (n == 6)
            {
                a.Add(new Vector2(1640, 430));
                Curve(a, new Vector2(1530, 150), new Vector2(1180, 170), new Vector2(1100, 500));
                Curve(a, new Vector2(1055, 650), new Vector2(1040, 820), new Vector2(1080, 970));
                b.Add(new Vector2(1080, 970));
                Curve(b, new Vector2(1090, 1340), new Vector2(1680, 1380), new Vector2(1680, 980));
                Curve(b, new Vector2(1670, 630), new Vector2(1150, 600), new Vector2(1080, 970));
            }
            else if (n == 7)
            {
                a.AddRange(new[] { new Vector2(1053, 284), new Vector2(1650, 284) });
                Curve(a, new Vector2(1710, 280), new Vector2(1540, 470), new Vector2(1460, 700));
                Curve(a, new Vector2(1380, 930), new Vector2(1376, 1130), new Vector2(1376, 1288));
                return new[] { Normalize(a) };
            }
            else if (n == 8)
            {
                a.Add(new Vector2(1376, 197));
                Curve(a, new Vector2(1050, 160), new Vector2(940, 560), new Vector2(1376, 753));
                b.Add(new Vector2(1376, 753));
                Curve(b, new Vector2(1790, 920), new Vector2(1810, 1360), new Vector2(1376, 1350));
                Curve(b, new Vector2(950, 1350), new Vector2(960, 920), new Vector2(1376, 753));
                var c = new List<Vector2> { new Vector2(1376, 753) };
                Curve(c, new Vector2(1800, 590), new Vector2(1700, 160), new Vector2(1376, 197));
                // Joined sections avoid ambiguous progress at the crossing. They need no finger lifts.
                return new[] { Normalize(a), Normalize(b), Normalize(c) };
            }
            else if (n == 9)
            {
                a.Add(new Vector2(1680, 540));
                Curve(a, new Vector2(1665, 110), new Vector2(1100, 110), new Vector2(1075, 520));
                Curve(a, new Vector2(1030, 950), new Vector2(1590, 1010), new Vector2(1680, 540));
                b.Add(new Vector2(1680, 540));
                Curve(b, new Vector2(1730, 930), new Vector2(1630, 1320), new Vector2(1390, 1320));
                Curve(b, new Vector2(1220, 1330), new Vector2(1140, 1260), new Vector2(1095, 1155));
            }
            else if (n == 10)
            {
                a.AddRange(new[] { new Vector2(688, 540), new Vector2(1028, 263), new Vector2(1028, 1290) });
                b.Add(new Vector2(1725, 248));
                Curve(b, new Vector2(1290, 220), new Vector2(1290, 1310), new Vector2(1725, 1293));
                Curve(b, new Vector2(2160, 1310), new Vector2(2160, 220), new Vector2(1725, 248));
                return new[] { Normalize(a, 2048), Normalize(b, 2048) };
            }
            else throw new ArgumentOutOfRangeException(nameof(n));
            return new[] { Normalize(a), Normalize(b) };
        }

        static Vector2[] Normalize(IEnumerable<Vector2> points, int size = 1536) => points
            .Select(p => new Vector2((p.x - (2752 - size) * .5f) / size,
                1f - (p.y + (size - 1536) * .5f) / size)).ToArray();

        static void Curve(List<Vector2> points, Vector2 control1, Vector2 control2, Vector2 end)
        {
            Vector2 start = points[points.Count - 1];
            for (int i = 1; i <= 40; i++)
            {
                float t = i / 40f, u = 1f - t;
                points.Add(u * u * u * start + 3f * u * u * t * control1 + 3f * u * t * t * control2 + t * t * t * end);
            }
        }

        static Sprite CreateArtwork(int number, Vector2[][] paths, out Sprite template, out Texture2D progress)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            source.LoadImage(File.ReadAllBytes(Art + number + ".jpeg"));
            if (source.width != 2752 || source.height != 1536)
                throw new InvalidOperationException("Unexpected source dimensions for " + number);
            const int width = 2752, height = 1536, tile = 768;
            int size = number == 10 ? 2048 : height;
            int offset = (width - size) / 2, padding = (size - height) / 2;
            var pixels = source.GetPixels32();
            var outside = new bool[pixels.Length];
            Flood(pixels, outside, 0, width);
            // Exclude the enclosed white counter of 4 from all fill masks.
            if (number == 4) Flood(pixels, outside, (size - 650) * width + 1370, width);
            if (number == 6) Flood(pixels, outside, (height - 980) * width + 1385, width);
            if (number == 8)
            {
                Flood(pixels, outside, (height - 460) * width + 1376, width);
                Flood(pixels, outside, (height - 1090) * width + 1376, width);
            }
            if (number == 9) Flood(pixels, outside, (height - 540) * width + 1376, width);
            if (number == 10) Flood(pixels, outside, (height - 770) * width + 1725, width);
            var art = new Color32[size * size];
            var mask = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    int dst = y * size + x, sourceY = y - padding;
                    if (sourceY < 0 || sourceY >= height)
                    {
                        art[dst] = new Color32(255, 255, 255, 255);
                        continue;
                    }
                    int src = sourceY * width + x + offset;
                    art[dst] = pixels[src];
                    mask[dst] = new Color32(255, 255, 255, !outside[src] && pixels[src].r >= 245 ? (byte)255 : (byte)0);
                }
            UnityEngine.Object.DestroyImmediate(source);
            Mode4NumberSetup.WriteTexture(Art + number + "_Template.png", size, size, art, true, true);
            Mode4NumberSetup.WriteTexture(Art + number + "_TraceMask.png", size, size, mask, true, false);
            int area = tile * tile;
            var atlas = new Color32[area * (paths.Length + 1)];
            for (int y = 0; y < tile; y++)
                for (int x = 0; x < tile; x++)
                {
                    int mx = Mathf.Min(size - 1, (int)((x + .5f) * size / tile));
                    int my = Mathf.Min(size - 1, (int)((y + .5f) * size / tile));
                    if (mask[my * size + mx].a == 0) continue;
                    int owner = 0;
                    float sourceX = mx + offset, imageY = height - 1 - (my - padding);
                    if (number == 4 && sourceX > 1455 && sourceX < 1645) owner = 1;
                    if (number == 5 && imageY < 390) owner = 1;
                    var point = new Vector2((x + .5f) / tile, (y + .5f) / tile);
                    if (number == 6 || number == 8 || number == 9)
                    {
                        float best = float.MaxValue;
                        for (int i = 0; i < paths.Length; i++)
                        {
                            float distance = Distance(paths[i], point);
                            if (distance < best) { best = distance; owner = i; }
                        }
                    }
                    if (number == 10) owner = sourceX > 1200 ? 1 : 0;
                    float amount = Project(paths[owner], point);
                    atlas[owner * area + y * tile + x] = new Color32((byte)Mathf.RoundToInt(amount * 255), 255, 255, 255);
                    atlas[paths.Length * area + y * tile + x] = new Color32(0, 255, 255, 255);
                }
            Mode4NumberSetup.WriteTexture(Art + number + "_StrokeProgress.png", tile, tile * (paths.Length + 1), atlas, false, false);
            template = AssetDatabase.LoadAssetAtPath<Sprite>(Art + number + "_Template.png");
            progress = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + number + "_StrokeProgress.png");
            return AssetDatabase.LoadAssetAtPath<Sprite>(Art + number + "_TraceMask.png");
        }

        static float Distance(Vector2[] path, Vector2 p)
        {
            float best = float.MaxValue;
            for (int i = 1; i < path.Length; i++)
            {
                Vector2 d = path[i] - path[i - 1];
                float t = Mathf.Clamp01(Vector2.Dot(p - path[i - 1], d) / d.sqrMagnitude);
                best = Mathf.Min(best, (p - path[i - 1] - t * d).sqrMagnitude);
            }
            return best;
        }

        static float Project(Vector2[] path, Vector2 p)
        {
            float best = float.MaxValue, arc = 0, total = 0;
            for (int i = 1; i < path.Length; i++)
            {
                Vector2 d = path[i] - path[i - 1];
                float length = d.magnitude;
                float t = Mathf.Clamp01(Vector2.Dot(p - path[i - 1], d) / d.sqrMagnitude);
                float distance = (p - path[i - 1] - t * d).sqrMagnitude;
                if (distance < best) { best = distance; arc = total + t * length; }
                total += length;
            }
            return total > 0 ? arc / total : 0;
        }

        static void Flood(Color32[] pixels, bool[] visited, int seed, int width)
        {
            var queue = new Queue<int>();
            Visit(pixels, visited, seed, queue);
            while (queue.Count > 0)
            {
                int i = queue.Dequeue(), x = i % width;
                if (x > 0) Visit(pixels, visited, i - 1, queue);
                if (x + 1 < width) Visit(pixels, visited, i + 1, queue);
                if (i >= width) Visit(pixels, visited, i - width, queue);
                if (i + width < pixels.Length) Visit(pixels, visited, i + width, queue);
            }
        }

        static void Visit(Color32[] pixels, bool[] visited, int i, Queue<int> queue)
        {
            if (visited[i] || pixels[i].r < 128) return;
            visited[i] = true;
            queue.Enqueue(i);
        }
    }
}
#endif
