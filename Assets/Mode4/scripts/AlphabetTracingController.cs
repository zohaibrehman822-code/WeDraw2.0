using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WeDraw.Mode4
{
    /// <summary>Accepts one finger at a time and traces the three authored A strokes in order.</summary>
    public class AlphabetTracingController : MonoBehaviour, IPointerDownHandler, IDragHandler,
        IPointerUpHandler, IInitializePotentialDragHandler
    {
        [Header("Scene references")]
        [SerializeField] AlphabetTraceGraphic traceGraphic;
        [SerializeField] RectTransform guideHand;
        [SerializeField] RectTransform startMarker;
        [SerializeField] TMP_Text instruction;
        [SerializeField] Image[] strokeIndicators;
        [SerializeField] GameObject tracingPanel;
        [SerializeField] GameObject selectionPanel;

        [Header("Tracing rules, in 600-unit board coordinates")]
        [SerializeField, Min(1f)] float pathTolerance = 42f;
        [SerializeField, Min(1f)] float resumeRadius = 56f;
        [SerializeField, Min(1f)] float maximumAdvance = 170f;
        [SerializeField, Min(1f)] float finishRadius = 23f;
        [SerializeField, Min(0f)] float handLead = 28f;

        int strokeIndex;
        float progress;
        int? activePointer;
        bool complete;

        public int CurrentStroke => strokeIndex;
        public float StrokeProgress => progress;
        public bool IsComplete => complete;

        void OnEnable()
        {
            ResetTracing();
        }

        void OnDisable()
        {
            activePointer = null;
        }

        public void ResetTracing()
        {
            activePointer = null;
            strokeIndex = 0;
            progress = 0f;
            complete = false;
            if (traceGraphic == null) return;
            traceGraphic.SetProgress(0, 0f);
            UpdateGuide();
        }

        public void Open()
        {
            if (selectionPanel != null) selectionPanel.SetActive(false);
            tracingPanel.SetActive(true);
            ResetTracing();
        }

        public void Close()
        {
            tracingPanel.SetActive(false);
            if (selectionPanel != null) selectionPanel.SetActive(true);
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            eventData.useDragThreshold = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (complete || activePointer.HasValue || eventData.button != PointerEventData.InputButton.Left) return;
            if (!TryGetPosition(eventData, out Vector2 position)) return;

            Vector2 expected = Vector2.Lerp(traceGraphic.GetStart(strokeIndex), traceGraphic.GetEnd(strokeIndex), progress);
            if (Vector2.Distance(position, expected) <= Scaled(resumeRadius))
                activePointer = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (complete || activePointer != eventData.pointerId) return;
            if (!TryGetPosition(eventData, out Vector2 position)) return;

            Vector2 start = traceGraphic.GetStart(strokeIndex);
            Vector2 end = traceGraphic.GetEnd(strokeIndex);
            Vector2 direction = end - start;
            float length = direction.magnitude;
            float projected = Mathf.Clamp01(Vector2.Dot(position - start, direction) / direction.sqrMagnitude);
            Vector2 nearest = Vector2.Lerp(start, end, projected);
            float advance = (projected - progress) * length;

            // Leaving the guide or skipping ahead preserves the last valid ink.
            if (Vector2.Distance(position, nearest) > Scaled(pathTolerance) ||
                advance < 0f || advance > Scaled(maximumAdvance)) return;

            progress = projected;
            if (Vector2.Distance(position, end) <= Scaled(finishRadius))
            {
                strokeIndex++;
                progress = 0f;
                // A new stroke always starts with a new touch.
                activePointer = null;
                if (strokeIndex == traceGraphic.StrokeCount)
                {
                    complete = true;
                    Debug.Log("Alphabet A tracing complete.", this);
                }
            }

            traceGraphic.SetProgress(strokeIndex, progress);
            UpdateGuide();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (activePointer == eventData.pointerId)
            {
                activePointer = null;
                UpdateGuide();
            }
        }

        bool TryGetPosition(PointerEventData eventData, out Vector2 position)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                traceGraphic.rectTransform, eventData.position, eventData.pressEventCamera, out position);
        }

        float Scaled(float value)
        {
            return value * traceGraphic.rectTransform.rect.width / 600f;
        }

        void UpdateGuide()
        {
            guideHand.gameObject.SetActive(!complete);
            startMarker.gameObject.SetActive(!complete);

            for (int i = 0; i < strokeIndicators.Length; i++)
                strokeIndicators[i].color = i < strokeIndex
                    ? new Color32(72, 192, 158, 255)
                    : i == strokeIndex ? new Color32(30, 75, 73, 255) : new Color32(213, 225, 216, 255);

            if (complete)
            {
                instruction.text = "";
                return;
            }

            instruction.text = strokeIndex == 0 ? "Trace up" : strokeIndex == 1 ? "Trace down" : "Trace across";
            Vector2 start = traceGraphic.GetStart(strokeIndex);
            Vector2 end = traceGraphic.GetEnd(strokeIndex);
            Vector2 inkPosition = Vector2.Lerp(start, end, progress);
            float length = Vector2.Distance(start, end);
            float lead = activePointer.HasValue ? Scaled(handLead) / length : 0f;
            Vector2 handPosition = Vector2.Lerp(start, end, Mathf.Min(1f, progress + lead));
            guideHand.anchoredPosition = handPosition;
            startMarker.anchoredPosition = inkPosition;
        }
    }
}
