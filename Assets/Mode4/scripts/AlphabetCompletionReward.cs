using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>Animates scene-authored completion artwork. Creates no runtime UI.</summary>
    public sealed class AlphabetCompletionReward : MonoBehaviour
    {
        [Header("Saved scene references")]
        [SerializeField] AlphabetTracingController tracing;
        [SerializeField] AlphabetTracingController nextLetter;
        [SerializeField] GameObject rewardPanel;
        [SerializeField] CanvasGroup rewardOpacity;
        [SerializeField] RectTransform apple;
        [SerializeField] RectTransform[] letterParts;
        [SerializeField] CanvasGroup[] letterOpacity;
        [SerializeField] GameObject[] tracingDetails;
        [SerializeField] RectTransform[] stars;
        [SerializeField] UnityEngine.UI.Button appleButton;
        [SerializeField] UnityEngine.UI.Button retryButton;
        [SerializeField] UnityEngine.UI.Button nextButton;
        [SerializeField] AlphabetBalloonCelebration balloonCelebration;

        [Header("Shared letter data")]
        [SerializeField] AlphabetLesson lesson;
        [SerializeField] AlphabetLessonPanel lessonPanel;
        [SerializeField] UnityEngine.UI.Image rewardImage;
        [SerializeField] TMPro.TMP_Text title;
        [SerializeField] TMPro.TMP_Text tapHint;
        [SerializeField] TMPro.TMP_Text nextLabel;
        [SerializeField] GameObject[] appleFace;
        [Tooltip("Pre-authored picture slots for number counting rewards. No images are created at runtime.")]
        [SerializeField] UnityEngine.UI.Image[] countingPictures = new UnityEngine.UI.Image[0];

        [Header("Optional audio - drag clips here")]
        [SerializeField] AudioSource voiceSource;
        [SerializeField] AudioSource effectsSource;
        [Tooltip("Plays first on every letter completion, before the letter's voice.")]
        [SerializeField] AudioClip celebrationSound;
        [Tooltip("Voice saying A for Apple.")]
        [SerializeField, HideInInspector] AudioClip rewardVoice;
        [Tooltip("Voice saying Apple, played when the apple is tapped.")]
        [SerializeField, HideInInspector] AudioClip appleVoice;
        [SerializeField, HideInInspector] AudioClip successSound;

        [Header("Animation")]
        [SerializeField, Min(0.1f)] float letterBounceDuration = 0.45f;
        [SerializeField, Min(0.1f)] float letterMoveDuration = 0.55f;
        [SerializeField] Vector2 completedLetterPosition = new Vector2(-215f, 12f);
        [SerializeField, Range(0.3f, 1f)] float completedLetterScale = 0.72f;
        [SerializeField, Min(0.1f)] float applePopDuration = 0.55f;
        [SerializeField, Min(0.1f)] float idleBobDuration = 1.15f;
        [SerializeField, Range(0f, 12f)] float idleBobHeight = 7f;

        Sequence reveal;
        Sequence tap;
        Tween idle;
        Vector2 appleRest;
        bool initialized;
        bool showing;
        Coroutine completionAudio;
        bool completionAudioPlaying;

        public void ConfigureLesson(AlphabetLesson selected, AlphabetLessonPanel panel)
        {
            HideReward();
            lesson = selected;
            lessonPanel = panel;
            ApplyRewardContent();
        }

        void ApplyRewardContent()
        {
            if (lesson == null) return;
            bool hasPicture = lesson.rewardPicture != null;
            bool isNumber = int.TryParse(lesson.letter, out int number);
            rewardImage.sprite = hasPicture ? lesson.rewardPicture : lesson.letterSprite;
            rewardImage.preserveAspect = true;
            bool counting = hasPicture && isNumber && number > 1 && number <= countingPictures.Length;
            rewardImage.enabled = !counting;
            for (int i = 0; i < countingPictures.Length; i++)
            {
                var picture = countingPictures[i];
                picture.gameObject.SetActive(counting && i < number);
                if (!counting || i >= number) continue;
                picture.sprite = lesson.rewardPicture;
                picture.preserveAspect = true;
                int columns = number <= 4 ? 2 : number <= 6 ? 3 : number <= 8 ? 4 : 5;
                int rows = Mathf.CeilToInt((float)number / columns);
                int row = i / columns;
                int rowCount = Mathf.Min(columns, number - row * columns);
                float pitch = rewardImage.rectTransform.rect.width / columns;
                picture.rectTransform.sizeDelta = new Vector2(pitch - 12f, rows == 1 ? 240f : 146f);
                picture.rectTransform.anchoredPosition = new Vector2(
                    (i % columns - (rowCount - 1) * .5f) * pitch,
                    ((rows - 1) * .5f - row) * 160f);
            }
            title.text = hasPicture && !string.IsNullOrWhiteSpace(lesson.rewardWord)
                ? "<color=#D94332>" + lesson.letter + "</color>" + (isNumber ? " " : " for ") + lesson.rewardWord
                : "You wrote " + lesson.letter + "!";
            tapHint.text = hasPicture && !string.IsNullOrWhiteSpace(lesson.rewardWord)
                ? "Tap the " + lesson.rewardWord.ToLowerInvariant() + "!" : isNumber ? "Tap the number!" : "Tap the letter!";
            foreach (GameObject part in appleFace) part.SetActive(hasPicture && !counting && lesson.showAppleFace);
            nextLabel.text = lessonPanel != null && lessonPanel.HasNext
                ? (isNumber ? "Next number  >" : "Next letter  >")
                : (isNumber ? "Choose a number" : "Choose a letter");
        }

        void Awake()
        {
            appleRest = apple.anchoredPosition;
            initialized = true;
            appleButton.onClick.AddListener(TapApple);
            retryButton.onClick.AddListener(Retry);
            nextButton.onClick.AddListener(NextLetter);
            HideReward();
        }

        void OnDisable() => HideReward();

        void OnDestroy()
        {
            appleButton.onClick.RemoveListener(TapApple);
            retryButton.onClick.RemoveListener(Retry);
            nextButton.onClick.RemoveListener(NextLetter);
        }

        public void ShowReward()
        {
            // Only genuine tracing completion may trigger the reward, never the opening demo.
            if (showing || !tracing.IsComplete || !isActiveAndEnabled) return;
            ApplyRewardContent();
            showing = true;
            completionAudioPlaying = true;
            completionAudio = StartCoroutine(PlayCompletionAudio());
            if (balloonCelebration != null) balloonCelebration.PlayCelebration();
            reveal = DOTween.Sequence().SetUpdate(true);
            foreach (RectTransform part in letterParts)
                reveal.Insert(0f, part.DOPunchScale(Vector3.one * 0.065f, letterBounceDuration, 1, 0.35f));
            reveal.AppendInterval(0.08f);
            reveal.AppendCallback(() =>
            {
                // Keep the child's finished letter visible as it moves beside the reward.
                foreach (CanvasGroup part in letterOpacity) part.alpha = 1f;
                foreach (GameObject detail in tracingDetails) detail.SetActive(false);
                rewardPanel.SetActive(true);
                rewardOpacity.alpha = 0f;
                rewardOpacity.interactable = false;
                apple.localScale = Vector3.one * 0.65f;
                apple.anchoredPosition = appleRest;
                foreach (RectTransform star in stars)
                {
                    star.gameObject.SetActive(true);
                    star.localScale = Vector3.zero;
                }
            });
            float moveStart = reveal.Duration();
            foreach (RectTransform part in letterParts)
            {
                reveal.Insert(moveStart, part.DOAnchorPos(completedLetterPosition, letterMoveDuration).SetEase(Ease.InOutCubic));
                reveal.Insert(moveStart, part.DOScale(completedLetterScale, letterMoveDuration).SetEase(Ease.InOutCubic));
            }
            reveal.Insert(moveStart + letterMoveDuration * 0.35f, rewardOpacity.DOFade(1f, 0.2f));
            reveal.Insert(moveStart + letterMoveDuration * 0.5f,
                apple.DOScale(1f, applePopDuration).SetEase(Ease.OutBack, 1.25f));
            for (int i = 0; i < stars.Length; i++)
                reveal.Insert(moveStart + letterMoveDuration * 0.65f + i * 0.045f,
                    stars[i].DOScale(1f, 0.36f).SetEase(Ease.OutBack));
            reveal.OnComplete(() =>
            {
                rewardOpacity.interactable = true;
                idle = apple.DOAnchorPosY(appleRest.y + idleBobHeight, idleBobDuration)
                    .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            });
        }

        public void TapApple()
        {
            if (!showing || !rewardPanel.activeSelf || !rewardOpacity.interactable) return;
            if (tap != null && tap.IsActive() && tap.IsPlaying()) return;
            // Early taps animate without interrupting the celebration/first pronunciation.
            if (!completionAudioPlaying) Play(voiceSource, LetterVoice);
            apple.localScale = Vector3.one;
            apple.localRotation = Quaternion.identity;
            tap = DOTween.Sequence().SetUpdate(true);
            tap.Append(apple.DOPunchScale(Vector3.one * 0.12f, 0.5f, 2, 0.35f));
            tap.Join(apple.DOPunchRotation(new Vector3(0f, 0f, 7f), 0.5f, 2, 0.3f));
        }

        public void Retry()
        {
            if (showing) tracing.ResetTracing();
        }

        public void NextLetter()
        {
            if (showing && lessonPanel != null)
            {
                lessonPanel.OpenNext();
                return;
            }
            if (!showing || nextLetter == null) return;
            tracing.Close();
            nextLetter.Open();
        }

        public void HideReward()
        {
            if (completionAudio != null) StopCoroutine(completionAudio);
            completionAudio = null;
            completionAudioPlaying = false;
            if (balloonCelebration != null) balloonCelebration.StopCelebration();
            reveal?.Kill();
            tap?.Kill();
            idle?.Kill();
            reveal = null;
            tap = null;
            idle = null;
            showing = false;
            if (voiceSource != null) voiceSource.Stop();
            if (effectsSource != null) effectsSource.Stop();
            if (rewardPanel != null) rewardPanel.SetActive(false);
            if (rewardOpacity != null)
            {
                rewardOpacity.alpha = 0f;
                rewardOpacity.interactable = false;
            }
            if (apple != null)
            {
                apple.localScale = Vector3.one;
                apple.localRotation = Quaternion.identity;
                if (initialized) apple.anchoredPosition = appleRest;
            }
            foreach (RectTransform part in letterParts)
            {
                part.anchoredPosition = Vector2.zero;
                part.localScale = Vector3.one;
            }
            foreach (CanvasGroup part in letterOpacity) part.alpha = 1f;
            foreach (GameObject detail in tracingDetails) detail.SetActive(true);
            foreach (RectTransform star in stars)
            {
                star.localScale = Vector3.one;
                star.gameObject.SetActive(false);
            }
        }

        static void Play(AudioSource source, AudioClip clip)
        {
            if (source == null || clip == null) return;
            source.Stop();
            source.clip = clip;
            source.loop = false;
            source.Play();
        }

        AudioClip LetterVoice => lesson != null
            ? (lesson.completionVoice != null ? lesson.completionVoice : lesson.objectTapVoice)
            : (rewardVoice != null ? rewardVoice : appleVoice);

        IEnumerator PlayCompletionAudio()
        {
            AudioClip celebration = celebrationSound != null ? celebrationSound
                : lesson != null ? lesson.successSound : successSound;
            if (effectsSource != null && celebration != null)
            {
                Play(effectsSource, celebration);
                while (effectsSource.isPlaying) yield return null;
            }
            if (voiceSource != null && LetterVoice != null)
            {
                Play(voiceSource, LetterVoice);
                while (voiceSource.isPlaying) yield return null;
            }
            completionAudioPlaying = false;
            completionAudio = null;
        }
    }
}
