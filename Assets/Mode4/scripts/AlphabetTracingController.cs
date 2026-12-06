using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WeDraw.Mode4
{
    /// <summary>Guides one finger through the authored strokes with forgiving, recoverable input.</summary>
    public class AlphabetTracingController : MonoBehaviour, IPointerDownHandler, IDragHandler,
        IPointerUpHandler, IInitializePotentialDragHandler
    {
        [Header("Scene references")]
        [SerializeField] AlphabetTraceGraphic traceGraphic;
        [SerializeField] RectTransform guideHand;
        [SerializeField] CanvasGroup handOpacity;
        [SerializeField] RectTransform startMarker;
        [SerializeField] RectTransform startHalo;
        [SerializeField] RectTransform directionArrow;
        [SerializeField] TMP_Text instruction;
        [SerializeField] Image[] strokeIndicators;
        [SerializeField] GameObject tracingPanel;
        [SerializeField] GameObject selectionPanel;

        [Header("Tracing rules, in 600-unit board coordinates")]
        [SerializeField, Min(1f)] float pathTolerance = 60f;
        [SerializeField, Min(1f)] float resumeRadius = 76f;
        [SerializeField, Min(1f)] float finishRadius = 36f;
        [SerializeField, Min(0f)] float handLead = 18f;

        [Header("Opening demonstration")]
        [Tooltip("Hand speed in 600-unit board coordinates per second. Higher values play the opening demo faster.")]
        [SerializeField, Min(1f)] float demoSpeed = 850f;

        [Header("Motion")]
        [SerializeField, Min(0.01f)] float inkSmoothTime = 0.055f;
        [SerializeField, Min(0.01f)] float handSmoothTime = 0.075f;

        Coroutine openingDemo;
        bool demonstrating;
        readonly Queue<Vector2> pendingPositions = new Queue<Vector2>();
        bool awaitingLift;
        int strokeIndex;
        float progress;
        float displayedProgress;
        float inkVelocity;
        Vector2 handVelocity;
        int? activePointer;
        bool needsResume;
        bool complete;

        public int CurrentStroke => strokeIndex;
        public float StrokeProgress => progress;
        public bool IsComplete => complete;

        void OnEnable()
        {
            if (Application.isPlaying) PlayOpeningDemo();
            else ResetTracing();
        }

        void OnDisable()
        {
            StopOpeningDemo();
            activePointer = null;
            pendingPositions.Clear();
        }

        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) ReleasePointer();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) ReleasePointer();
        }

        void Update()
        {
            if (traceGraphic == null || complete || demonstrating) return;

            float next = Mathf.SmoothDamp(displayedProgress, progress, ref inkVelocity,
                inkSmoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
            displayedProgress = Mathf.Clamp(next, displayedProgress, progress);
            traceGraphic.SetProgress(strokeIndex, displayedProgress);

            if (progress >= 1f && displayedProgress >= 0.999f)
            {
                AdvanceStroke();
                return;
            }
            UpdateGuide(false);
        }

        public void ResetTracing()
        {
            StopOpeningDemo();
            activePointer = null;
            pendingPositions.Clear();
            awaitingLift = false;
            needsResume = false;
            strokeIndex = 0;
            progress = 0f;
            displayedProgress = 0f;
            inkVelocity = 0f;
            handVelocity = Vector2.zero;
            complete = false;
            if (traceGraphic == null) return;
            traceGraphic.SetProgress(0, 0f);
            if (handOpacity != null) handOpacity.alpha = 1f;
            RefreshInstruction();
            UpdateGuide(true);
        }

        public void Open()
        {
            if (selectionPanel != null) selectionPanel.SetActive(false);
            bool alreadyOpen = tracingPanel.activeSelf;
            tracingPanel.SetActive(true);
            if (alreadyOpen) PlayOpeningDemo();
        }

        void PlayOpeningDemo()
        {
            ResetTracing();
            if (traceGraphic == null || !isActiveAndEnabled) return;
            demonstrating = true;
            openingDemo = StartCoroutine(DemonstrateOpening());
        }

        IEnumerator DemonstrateOpening()
        {
            RefreshInstruction();
            UpdateGuide(true);
            // The tutorial moves the hand while player ink remains clear.
            // Show the start point for a frame before consuming animation time.
            yield return null;
            for (int index = 0; index < traceGraphic.StrokeCount; index++)
            {
                strokeIndex = index;
                progress = 0f;
                displayedProgress = 0f;
                if (handOpacity != null) handOpacity.alpha = 1f;
                UpdateGuide(true);

                float length = Vector2.Distance(traceGraphic.GetStart(index), traceGraphic.GetEnd(index));
                while (progress < 1f)
                {
                    float step = Scaled(Mathf.Max(1f, demoSpeed)) * Time.unscaledDeltaTime / Mathf.Max(1f, length);
                    progress = Mathf.MoveTowards(progress, 1f, step);
                    displayedProgress = progress;
                    UpdateGuide(true);
                    yield return null;
                }

                if (index == 1)
                {
                    // Demonstrate lifting between the joined diagonals and the separate middle line.
                    guideHand.gameObject.SetActive(false);
                    yield return new WaitForSecondsRealtime(0.12f);
                }
            }

            guideHand.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.25f);
            openingDemo = null;
            ResetTracing();
        }

        void StopOpeningDemo()
        {
            if (openingDemo != null)
            {
                StopCoroutine(openingDemo);
                openingDemo = null;
            }
            demonstrating = false;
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
            if (demonstrating || complete || progress >= 1f || activePointer.HasValue ||
                eventData.button != PointerEventData.InputButton.Left) return;
            if (!TryGetPosition(eventData, out Vector2 position)) return;
            if (Vector2.Distance(position, CurrentPoint(progress)) > Scaled(resumeRadius)) return;

            activePointer = eventData.pointerId;
            needsResume = false;
            RefreshInstruction();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (demonstrating || complete || awaitingLift || activePointer != eventData.pointerId) return;
            if (!TryGetPosition(eventData, out Vector2 position)) return;
            if (progress >= 1f)
            {
                pendingPositions.Enqueue(position);
                return;
            }
            TracePosition(position);
        }

        void TracePosition(Vector2 position)
        {
            Vector2 start = traceGraphic.GetStart(strokeIndex);
            Vector2 end = traceGraphic.GetEnd(strokeIndex);
            Vector2 direction = end - start;
            float projected = Mathf.Clamp01(Vector2.Dot(position - start, direction) / direction.sqrMagnitude);
            Vector2 nearest = Vector2.Lerp(start, end, projected);

            if (Vector2.Distance(position, nearest) > Scaled(pathTolerance))
            {
                needsResume = true;
                RefreshInstruction();
                return;
            }
            // An excursion can resume at the last valid point, without lifting the finger.
            if (needsResume && Vector2.Distance(position, CurrentPoint(progress)) > Scaled(resumeRadius)) return;
            needsResume = false;

            // A fast continuous swipe is accepted. Small backward movements never erase progress.
            progress = Mathf.Max(progress, projected);
            if (Vector2.Distance(position, end) <= Scaled(finishRadius)) progress = 1f;
            RefreshInstruction();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (activePointer == eventData.pointerId) ReleasePointer();
        }

        void ReleasePointer()
        {
            activePointer = null;
            awaitingLift = false;
            needsResume = false;
            if (!complete && instruction != null) RefreshInstruction();
        }

        void AdvanceStroke()
        {
            strokeIndex++;
            progress = 0f;
            displayedProgress = 0f;
            inkVelocity = 0f;
            handVelocity = Vector2.zero;
            needsResume = false;
            complete = strokeIndex == traceGraphic.StrokeCount;
            awaitingLift = strokeIndex == 2 && activePointer.HasValue;
            if (handOpacity != null && (!activePointer.HasValue || awaitingLift)) handOpacity.alpha = 0f;
            traceGraphic.SetProgress(strokeIndex, 0f);

            if (complete)
            {
                activePointer = null;
                awaitingLift = false;
                pendingPositions.Clear();
                Debug.Log("Alphabet A tracing complete.", this);
            }
            else if (strokeIndex == 1)
            {
                // Keep the same touch through the apex and preserve fast downward movement.
                while (pendingPositions.Count > 0 && progress < 1f)
                    TracePosition(pendingPositions.Dequeue());
            }
            else
            {
                // The middle line starts only with a new touch after both diagonals.
                pendingPositions.Clear();
            }

            RefreshInstruction();
            UpdateGuide(true);
        }

        bool TryGetPosition(PointerEventData eventData, out Vector2 position)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                traceGraphic.rectTransform, eventData.position, eventData.pressEventCamera, out position);
        }

        Vector2 CurrentPoint(float amount)
        {
            return Vector2.Lerp(traceGraphic.GetStart(strokeIndex), traceGraphic.GetEnd(strokeIndex), amount);
        }

        float Scaled(float value)
        {
            return value * traceGraphic.rectTransform.rect.width / 600f;
        }

        void RefreshInstruction()
        {
            if (demonstrating) instruction.text = "Watch the hand";
            else if (complete) instruction.text = "";
            else if (awaitingLift) instruction.text = "Lift your finger for the middle line";
            else if (needsResume) instruction.text = "Come back to the dot";
            else if (!activePointer.HasValue && progress < 1f) instruction.text = "Start at the dot";
            else instruction.text = strokeIndex == 0 ? "Trace up" : strokeIndex == 1 ? "Trace down" : "Trace across";
        }

        void UpdateGuide(bool snapHand)
        {
            bool guiding = !complete;
            guideHand.gameObject.SetActive(guiding);
            startMarker.gameObject.SetActive(guiding && !demonstrating);
            if (startHalo != null) startHalo.gameObject.SetActive(guiding && !demonstrating && (!activePointer.HasValue || needsResume || awaitingLift));
            if (directionArrow != null) directionArrow.gameObject.SetActive(guiding && !demonstrating && displayedProgress < 0.88f);

            int indicatorStroke = demonstrating ? -1 : strokeIndex;
            for (int i = 0; i < strokeIndicators.Length; i++)
            {
                strokeIndicators[i].color = i < indicatorStroke
                    ? new Color32(72, 192, 158, 255)
                    : i == indicatorStroke ? new Color32(39, 164, 224, 255) : new Color32(213, 225, 216, 255);
                strokeIndicators[i].rectTransform.localScale = Vector3.one * (i == indicatorStroke ? 1.15f : 1f);
            }
            if (complete) return;

            Vector2 start = traceGraphic.GetStart(strokeIndex);
            Vector2 end = traceGraphic.GetEnd(strokeIndex);
            float length = Vector2.Distance(start, end);
            bool tracing = activePointer.HasValue && !needsResume && !awaitingLift;
            float lead = tracing ? Scaled(handLead) / length : 0f;
            Vector2 handTarget = CurrentPoint(Mathf.Min(1f, displayedProgress + lead));
            if (snapHand) guideHand.anchoredPosition = handTarget;
            else guideHand.anchoredPosition = Vector2.SmoothDamp(guideHand.anchoredPosition, handTarget,
                ref handVelocity, handSmoothTime, Mathf.Infinity, Time.unscaledDeltaTime);

            startMarker.anchoredPosition = CurrentPoint(displayedProgress);
            if (startHalo != null)
            {
                startHalo.anchoredPosition = startMarker.anchoredPosition;
                float pulse = 1f + Mathf.Sin(Time.unscaledTime * Mathf.PI * 1.8f) * 0.1f;
                startHalo.localScale = Vector3.one * pulse;
            }
            if (directionArrow != null)
            {
                directionArrow.anchoredPosition = CurrentPoint(Mathf.Min(0.98f, displayedProgress + Scaled(70f) / length));
                directionArrow.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(end.y - start.y, end.x - start.x) * Mathf.Rad2Deg - 90f);
            }
            if (handOpacity != null)
                handOpacity.alpha = Mathf.MoveTowards(handOpacity.alpha, tracing ? 0.8f : 1f, Time.unscaledDeltaTime * 8f);
        }
    }
}







