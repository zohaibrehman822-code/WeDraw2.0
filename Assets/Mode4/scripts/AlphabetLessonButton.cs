using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>Inspector assignment for a selection button and its letter asset.</summary>
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    public sealed class AlphabetLessonButton : MonoBehaviour
    {
        [SerializeField] AlphabetLessonPanel panel;
        [SerializeField] AlphabetLesson lesson;

        public void OpenLesson()
        {
            if (panel != null) panel.OpenLesson(lesson);
        }
    }
}
