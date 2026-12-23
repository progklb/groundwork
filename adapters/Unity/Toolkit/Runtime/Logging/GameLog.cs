using Groundwork.Logging;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// The log of the game, which writes to Unity's console and is filtered by <see cref="LogSettings"/>. Keep one per topic:
    /// <c>private static readonly TopicLog Log = GameLog.For("ai");</c>
    /// </summary>
    public static class GameLog
    {
        /// <summary>The log itself, to hand to packages that want one or to send somewhere else as well.</summary>
        public static Log Log { get; } = Create();

        public static TopicLog For(string topic) => Log.For(topic);

        internal static void Use(LogSettings settings)
        {
            Log.ClearLevels();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Log.MinimumLevel = settings.MinimumLevel;
            foreach (var topic in settings.Topics) Log.SetLevel(topic.Name, topic.Level);
#else
            Log.MinimumLevel = settings.ReleaseLevel;
#endif
        }

        // Not in Create, because Unity can't load assets yet while static fields are being filled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void UseSettings() => Use(LogSettings.Instance);

        private static Log Create()
        {
            var log = new Log();
            log.Written += Print;
            return log;
        }

        [HideInCallstack]
        private static void Print(LogEntry entry)
        {
            string line = $"[{entry.Topic}] {entry.Message}";
            if (entry.Level == LogLevel.Error) Debug.LogError(line);
            else if (entry.Level == LogLevel.Warning) Debug.LogWarning(line);
            else Debug.Log(line);
        }
    }
}
