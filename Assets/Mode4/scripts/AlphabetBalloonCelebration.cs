using DG.Tweening;
using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>Floats five saved UI balloons through the viewport on each completed attempt.</summary>
    public sealed class AlphabetBalloonCelebration : MonoBehaviour
    {
        [Header("Saved scene references")]
        [SerializeField] RectTransform flightArea;
        [SerializeField] RectTransform[] balloons;

        [Header("Flight animation")]
        [SerializeField, Min(0.5f)] float flyDuration = 3.4f;
        [SerializeField, Min(0f)] float launchSpacing = 0.15f;
        [SerializeField, Range(0f, 60f)] float swayDistance = 28f;

        Sequence flight;

        void OnDisable() => StopCelebration();

        public void PlayCelebration()
        {
            StopCelebration();
            if (!isActiveAndEnabled || flightArea == null || balloons == null || balloons.Length == 0) return;
            Canvas.ForceUpdateCanvases();
            Rect area = flightArea.rect;
            flight = DOTween.Sequence().SetUpdate(true);
            for (int i = 0; i < balloons.Length; i++)
            {
                RectTransform balloon = balloons[i];
                float fraction = balloons.Length > 1 ? (float)i / (balloons.Length - 1) : 0.5f;
                float x = Mathf.Lerp(area.xMin + area.width * 0.12f, area.xMax - area.width * 0.12f, fraction);
                float padding = balloon.rect.height * 0.6f + 40f;
                float bottom = area.yMin - padding;
                float top = area.yMax + padding;
                float phase = i * 0.85f;
                float progress = 0f;
                float duration = flyDuration * (i % 2 == 0 ? 1f : 0.93f);
                balloon.anchoredPosition = new Vector2(x, bottom);
                flight.InsertCallback(i * launchSpacing, () => balloon.gameObject.SetActive(true));
                flight.Insert(i * launchSpacing, DOTween.To(() => progress, value =>
                {
                    progress = value;
                    float wave = Mathf.Sin(value * Mathf.PI * 2f + phase);
                    balloon.anchoredPosition = new Vector2(x + wave * swayDistance, Mathf.Lerp(bottom, top, value));
                    balloon.localRotation = Quaternion.Euler(0f, 0f, wave * 5f);
                }, 1f, duration).SetEase(Ease.Linear));
            }
            flight.OnComplete(() =>
            {
                flight = null;
                HideBalloons();
            });
        }

        public void StopCelebration()
        {
            flight?.Kill();
            flight = null;
            HideBalloons();
        }

        void HideBalloons()
        {
            if (balloons == null) return;
            foreach (RectTransform balloon in balloons)
            {
                if (balloon == null) continue;
                balloon.gameObject.SetActive(false);
                balloon.localRotation = Quaternion.identity;
            }
        }
    }
}
