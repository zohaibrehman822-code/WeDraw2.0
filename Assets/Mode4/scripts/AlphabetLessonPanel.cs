using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>Loads letter data into a single, already-authored tracing board.</summary>
    public sealed class AlphabetLessonPanel : MonoBehaviour
    {
        [SerializeField] AlphabetLesson[] lessons;
        [SerializeField] AlphabetLesson currentLesson;
        [SerializeField] AlphabetTracingController tracing;
        [SerializeField] AlphabetTraceGraphic traceGraphic;
        [SerializeField] UnityEngine.UI.Image letterTemplate;
        [SerializeField] UnityEngine.UI.Image letterClip;
        [SerializeField] AlphabetCompletionReward reward;

        public AlphabetLesson CurrentLesson => currentLesson;
        public bool HasNext
        {
            get
            {
                int index = System.Array.IndexOf(lessons, currentLesson);
                return index >= 0 && index + 1 < lessons.Length;
            }
        }

        public void OpenLesson(AlphabetLesson lesson)
        {
            if (lesson == null || !lesson.HasTracingData) return;
            // Cancel old input, tutorial, audio and tweens before replacing any letter data.
            tracing.ResetTracing();
            currentLesson = lesson;
            traceGraphic.ApplyLesson(lesson);
            letterTemplate.sprite = lesson.letterSprite;
            letterTemplate.preserveAspect = true;
            letterClip.sprite = lesson.clipSprite;
            letterClip.preserveAspect = true;
            tracing.SetDemoSpeed(lesson.demoSpeed);
            reward.ConfigureLesson(lesson, this);
            tracing.Open();
        }

        public void OpenNext()
        {
            int index = System.Array.IndexOf(lessons, currentLesson);
            if (index >= 0 && index + 1 < lessons.Length) OpenLesson(lessons[index + 1]);
            else tracing.Close();
        }
    }
}
