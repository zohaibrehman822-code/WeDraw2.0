using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>Keeps the authored 1600x900 board centered and uniformly fitted inside a parent Canvas.</summary>
    [ExecuteAlways, RequireComponent(typeof(RectTransform))]
    public sealed class AlphabetBoardLayout : MonoBehaviour
    {
        static readonly Vector2 ReferenceSize = new Vector2(1600f, 900f);
        [SerializeField] UnityEngine.UI.Image background;
        RectTransform board;

        void OnEnable() => FitToParent();
        void LateUpdate() => FitToParent();

        public void FitToParent()
        {
            if (board == null) board = (RectTransform)transform;
            var parent = board.parent as RectTransform;
            // A standalone root Canvas already uses the board's CanvasScaler.
            if (parent == null || parent.GetComponentInParent<Canvas>(true) == null)
            {
                FitBackground(board.rect.size);
                return;
            }
            Vector2 size = parent.rect.size;
            if (size.x <= 0f || size.y <= 0f) return;
            float scale = Mathf.Min(size.x / ReferenceSize.x, size.y / ReferenceSize.y);
            Vector3 target = Vector3.one * scale;
            if ((board.localScale - target).sqrMagnitude > 0.00000001f) board.localScale = target;
            // Expand the existing opaque board backdrop to the full parent area.
            // The fixed-size Content child stays centered and uniformly scaled.
            Vector2 available = size / scale;
            if ((board.sizeDelta - available).sqrMagnitude > 0.0001f) board.sizeDelta = available;
            FitBackground(available);
        }

        void FitBackground(Vector2 available)
        {
            if (background == null || background.sprite == null) return;
            float aspect = background.sprite.rect.width / background.sprite.rect.height;
            float width = Mathf.Max(available.x, available.y * aspect);
            Vector2 target = new Vector2(width, width / aspect);
            if ((background.rectTransform.sizeDelta - target).sqrMagnitude > 0.0001f)
                background.rectTransform.sizeDelta = target;
        }
    }
}
