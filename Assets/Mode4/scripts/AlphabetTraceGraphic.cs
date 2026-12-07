using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Mode4
{
    /// <summary>Reveals each stroke through its own authored fill mask.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class AlphabetTraceGraphic : MaskableGraphic
    {
        [System.Serializable]
        public struct Stroke
        {
            public Vector2 start;
            public Vector2 end;
            public Vector2[] points;
            public bool liftBefore;
            public string instruction;
        }

        [SerializeField] Stroke[] strokes =
        {
            new Stroke { start = new Vector2(0.1901f, 0.1569f), end = new Vector2(0.5f, 0.84375f) },
            new Stroke { start = new Vector2(0.5f, 0.84375f), end = new Vector2(0.8099f, 0.1569f) },
            new Stroke { start = new Vector2(0.2676f, 0.3522f), end = new Vector2(0.7324f, 0.3522f) }
        };

        [Tooltip("Stroke tiles in tracing order, followed by the complete letter tile.")]
        [SerializeField] Texture2D strokeMasks;
        [SerializeField] Color inkColor = new Color32(72, 192, 158, 255);

        [SerializeField] string letter = "A";
        [SerializeField] bool useAuthoredStrokeRules;
        [SerializeField] bool useProgressTexture;

        readonly List<Vector2> visiblePolygon = new List<Vector2>(5);
        int currentStroke;
        float progress;

        public override Texture mainTexture => strokeMasks != null ? strokeMasks : Texture2D.whiteTexture;
        public int StrokeCount => strokes.Length;

        public string Letter => letter;
        public void ApplyLesson(AlphabetLesson lesson)
        {
            strokes = lesson.strokes;
            strokeMasks = lesson.strokeMasks;
            inkColor = lesson.inkColor;
            letter = lesson.letter;
            useAuthoredStrokeRules = true;
            useProgressTexture = lesson.useProgressTexture;
            material = lesson.inkMaterial;
            currentStroke = 0;
            progress = 0f;
            SetAllDirty();
        }

        public bool RequiresLiftBefore(int index) => useAuthoredStrokeRules ? strokes[index].liftBefore : index == 2;
        public string GetInstruction(int index)
        {
            if (!string.IsNullOrEmpty(strokes[index].instruction)) return strokes[index].instruction;
            return index == 0 ? "Trace up" : index == 1 ? "Trace down" : "Trace across";
        }

        int PointCount(int index) => strokes[index].points != null && strokes[index].points.Length >= 2 ? strokes[index].points.Length : 2;
        Vector2 NormalizedPoint(int index, int point)
        {
            Vector2[] path = strokes[index].points;
            if (path != null && path.Length >= 2) return path[point];
            return point == 0 ? strokes[index].start : strokes[index].end;
        }
        public Vector2 GetStart(int index) => ToLocal(NormalizedPoint(index, 0));
        public Vector2 GetEnd(int index) => ToLocal(NormalizedPoint(index, PointCount(index) - 1));

        public float GetStrokeLength(int index)
        {
            Rect area = rectTransform.rect;
            float length = 0f;
            for (int i = 1; i < PointCount(index); i++)
                length += Vector2.Scale(NormalizedPoint(index, i) - NormalizedPoint(index, i - 1), area.size).magnitude;
            return length;
        }

        public Vector2 GetPointAt(int index, float amount)
        {
            float remaining = GetStrokeLength(index) * Mathf.Clamp01(amount);
            Rect area = rectTransform.rect;
            for (int i = 1; i < PointCount(index); i++)
            {
                Vector2 start = area.min + Vector2.Scale(NormalizedPoint(index, i - 1), area.size);
                Vector2 end = area.min + Vector2.Scale(NormalizedPoint(index, i), area.size);
                float length = Vector2.Distance(start, end);
                if (remaining <= length) return Vector2.Lerp(start, end, length > 0f ? remaining / length : 0f);
                remaining -= length;
            }
            return GetEnd(index);
        }

        public void ProjectPoint(int index, Vector2 position, out float amount, out float distance)
        {
            Rect area = rectTransform.rect;
            float total = 0f;
            float nearestArc = 0f;
            float best = float.MaxValue;
            for (int i = 1; i < PointCount(index); i++)
            {
                Vector2 start = area.min + Vector2.Scale(NormalizedPoint(index, i - 1), area.size);
                Vector2 direction = Vector2.Scale(NormalizedPoint(index, i) - NormalizedPoint(index, i - 1), area.size);
                float length = direction.magnitude;
                if (length < 0.0001f) continue;
                float t = Mathf.Clamp01(Vector2.Dot(position - start, direction) / direction.sqrMagnitude);
                float squared = (position - start - direction * t).sqrMagnitude;
                if (squared < best) { best = squared; nearestArc = total + t * length; }
                total += length;
            }
            amount = total > 0f ? nearestArc / total : 0f;
            distance = Mathf.Sqrt(best);
        }

        public bool IsMovementOnPath(int index, float fromProgress, Vector2 position, float tolerance)
        {
            if (PointCount(index) == 2) return true;
            Vector2 from = GetPointAt(index, fromProgress);
            int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, position) / 18f));
            for (int i = 1; i < steps; i++)
            {
                ProjectPoint(index, Vector2.Lerp(from, position, (float)i / steps), out _, out float distance);
                if (distance > tolerance) return false;
            }
            return true;
        }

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
            if (strokeMasks == null || strokes.Length == 0) return;
            Rect area = rectTransform.rect;
            if (area.width <= 0f || area.height <= 0f) return;

            // Render the finished letter once to avoid seams between adjacent mask edges.
            bool finished = currentStroke >= strokes.Length;
            int firstTile = finished ? strokes.Length : 0;
            int tileLimit = finished ? strokes.Length + 1 : strokes.Length;
            for (int i = firstTile; i < tileLimit; i++)
            {
                float amount = finished || i < currentStroke ? 1f : i == currentStroke ? progress : 0f;
                if (amount <= 0f) continue;

                BuildVisiblePolygon(area, i, useProgressTexture ? 1f : amount);
                int first = mesh.currentVertCount;
                foreach (Vector2 point in visiblePolygon)
                {
                    Vector2 normalized = (point - area.min) / area.size;
                    Vector2 uv = new Vector2(normalized.x, (normalized.y + i) / (strokes.Length + 1));
                    UIVertex vertex = UIVertex.simpleVert;
                    vertex.position = point;
                    vertex.color = inkColor;
                    vertex.uv0 = new Vector4(uv.x, uv.y, useProgressTexture ? amount : 1f, 0f);
                    mesh.AddVert(vertex);
                }
                for (int vertex = 1; vertex < visiblePolygon.Count - 1; vertex++)
                    mesh.AddTriangle(first, first + vertex, first + vertex + 1);
            }
        }

        void BuildVisiblePolygon(Rect area, int index, float amount)
        {
            visiblePolygon.Clear();
            Vector2 bottomLeft = area.min;
            Vector2 topLeft = new Vector2(area.xMin, area.yMax);
            Vector2 topRight = area.max;
            Vector2 bottomRight = new Vector2(area.xMax, area.yMin);
            if (amount >= 1f)
            {
                visiblePolygon.Add(bottomLeft);
                visiblePolygon.Add(topLeft);
                visiblePolygon.Add(topRight);
                visiblePolygon.Add(bottomRight);
                return;
            }

            // Clip the rectangle at the finger's progress along the active stroke.
            // The texture tile confines the result to this stroke's own region.
            Vector2 start = GetStart(index);
            Vector2 direction = GetEnd(index) - start;
            float limit = direction.sqrMagnitude * amount;
            ClipEdge(bottomLeft, topLeft, start, direction, limit);
            ClipEdge(topLeft, topRight, start, direction, limit);
            ClipEdge(topRight, bottomRight, start, direction, limit);
            ClipEdge(bottomRight, bottomLeft, start, direction, limit);
        }

        void ClipEdge(Vector2 from, Vector2 to, Vector2 start, Vector2 direction, float limit)
        {
            float fromDistance = Vector2.Dot(from - start, direction) - limit;
            float toDistance = Vector2.Dot(to - start, direction) - limit;
            bool fromInside = fromDistance <= 0f;
            bool toInside = toDistance <= 0f;
            if (fromInside) visiblePolygon.Add(from);
            if (fromInside != toInside)
            {
                float intersection = fromDistance / (fromDistance - toDistance);
                visiblePolygon.Add(Vector2.Lerp(from, to, intersection));
            }
        }
    }
}





