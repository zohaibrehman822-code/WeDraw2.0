using UnityEngine;

namespace WeDraw.Mode4
{
    /// <summary>One letter's artwork, writing path and optional completion reward.</summary>
    [CreateAssetMenu(fileName = "Letter_", menuName = "WeDraw/Mode4/Alphabet Lesson")]
    public sealed class AlphabetLesson : ScriptableObject
    {
        [Header("Letter")]
        public string letter = "A";

        [Header("Reward - drag and drop here")]
        [Tooltip("Object shown when this letter is complete. Leave empty to celebrate with the letter itself.")]
        public Sprite rewardPicture;
        [Tooltip("For example Apple. Leave empty to use a simple letter-complete title.")]
        public string rewardWord;
        [Tooltip("Letter/word voice played after the shared celebration and replayed when the reward picture is tapped.")]
        public AudioClip completionVoice;
        [Tooltip("Fallback voice when Completion Voice is empty. Used for both completion and picture taps.")]
        public AudioClip objectTapVoice;
        public AudioClip successSound;
        [Tooltip("Adds the saved eyes/smile overlay to a plain apple. Disable for artwork with its own face or other objects.")]
        public bool showAppleFace;

        [Header("Opening thumb tutorial")]
        [Min(1f)] public float demoSpeed = 850f;

        [Header("Authored tracing data")]
        public Sprite letterSprite;
        public Sprite clipSprite;
        public Texture2D strokeMasks;
        public Material inkMaterial;
        public bool useProgressTexture;
        public Color inkColor = new Color32(72, 192, 158, 255);
        public AlphabetTraceGraphic.Stroke[] strokes;

        public bool HasTracingData => !string.IsNullOrWhiteSpace(letter) && letterSprite != null &&
            clipSprite != null && strokeMasks != null && strokes != null && strokes.Length > 0;
    }
}
