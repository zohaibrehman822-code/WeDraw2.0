using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Mode4
{
    /// <summary>Draws tracing ink inside the authored letter mask.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class AlphabetTraceGraphic : MaskableGraphic
    {
        [System.Serializable]
        public struct Stroke
        {
            public Vector2 start;
            public Vector2 end;
        }

        [SerializeField] Stroke[] strokes =
        {
            new Stroke { start = new Vector2(0.1901f, 0.1569f), end = new Vector2(0.5f, 0.84375f) },
            new Stroke { start = new Vector2(0.5f, 0.84375f), end = new Vector2(0.8099f, 0.1569f) },
            new Stroke { start = new Vector2(0.2676f, 0.3522f), end = new Vector2(0.7324f, 0.3522f) }
        };

        [SerializeField] Color inkColor = new Color32(72, 192, 158, 255);
        [SerializeField] float strokeWidth = 145f;

        int currentStroke;
        float progress;

        public int StrokeCount => strokes.Length;

        public Vector2 GetStart(int index) => ToLocal(strokes[index].start);
        public Vector2 GetEnd(int index) => ToLocal(strokes[index].end);

        public void SetProgress(int strokeIndex, float strokeProgress)
        {
            currentStroke = strokeIndex;
            progress = Mathf.Clamp01(strokeProgress);
            SetVerticesDirty();
        }

        Vector2 ToLocal(Vector2 point)
        {
            Rect area = rectTransform.rect;
            return area.min + Vector2.Scale(point, area.size);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float width = strokeWidth * rectTransform.rect.width / 600f;

            for (int i = 0; i < strokes.Length; i++)
            {
                float amount = i < currentStroke ? 1f : i == currentStroke ? progress : 0f;
                if (amount <= 0f) continue;
                AddCapsule(mesh, GetStart(i), Vector2.Lerp(GetStart(i), GetEnd(i), amount), width, inkColor);
            }
        }

        static void AddCapsule(VertexHelper mesh, Vector2 start, Vector2 end, float width, Color tint)
        {
            Vector2 normal = (end - start).normalized;
            if (normal.sqrMagnitude < 0.001f) normal = Vector2.up;
            Vector2 side = new Vector2(-normal.y, normal.x) * width * 0.5f;
            int first = mesh.currentVertCount;
            mesh.AddVert(start - side, tint, Vector2.zero);
            mesh.AddVert(start + side, tint, Vector2.zero);
            mesh.AddVert(end + side, tint, Vector2.zero);
            mesh.AddVert(end - side, tint, Vector2.zero);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
            AddDisc(mesh, start, width * 0.5f, tint);
            AddDisc(mesh, end, width * 0.5f, tint);
        }

        static void AddDisc(VertexHelper mesh, Vector2 center, float radius, Color tint)
        {
            const int segments = 24;
            int first = mesh.currentVertCount;
            mesh.AddVert(center, tint, Vector2.zero);
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                mesh.AddVert(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, tint, Vector2.zero);
                if (i > 0) mesh.AddTriangle(first, first + i, first + i + 1);
            }
        }
    }
}



