using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Knows when the game is closing. This is apart from <see cref="Singleton{T}"/> because Unity doesn't call such methods in
    /// generic classes. It resets itself, since static values outlive play mode when domain reload is off.
    /// </summary>
    internal static class PlaySession
    {
        public static bool IsEnding { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Begin()
        {
            IsEnding = false;
            Application.quitting -= End;
            Application.quitting += End;
        }

        private static void End() => IsEnding = true;
    }
}
