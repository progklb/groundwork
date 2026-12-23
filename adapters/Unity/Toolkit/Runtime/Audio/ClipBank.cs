using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>A set of sounds that belong together, such as footsteps on grass, and how to play them.</summary>
    [CreateAssetMenu(fileName = "ClipBank", menuName = "Groundwork/Clip Bank")]
    public sealed class ClipBank : ScriptableObject
    {
        public enum PlayOrder { Shuffled, AsListed }

        public AudioClip[] Clips = new AudioClip[0];

        [Tooltip("Shuffled plays all of them before any comes back.")]
        public PlayOrder Order;

        [Tooltip("Keeps playing one clip after another until it is stopped.")]
        public bool Loops;

        [Min(0f), Tooltip("Seconds of silence between two clips.")]
        public float Pause;

        [Range(0f, 1f)]
        public float Volume = 1f;

        [Range(0f, 0.5f), Tooltip("How much higher or lower each clip may sound, so that repeats are harder to notice.")]
        public float PitchVariation;
    }
}
