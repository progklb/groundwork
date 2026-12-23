using System;
using Groundwork.Logging;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>What <see cref="GameLog"/> shows. Changes count at once, also in play mode.</summary>
    public sealed class LogSettings : SettingsAsset<LogSettings>
    {
        [Serializable]
        public sealed class Topic
        {
            public string Name = "";
            public LogLevel Level;
        }

        [Tooltip("Anything below this is left out.")]
        public LogLevel MinimumLevel = LogLevel.Info;

        [Tooltip("Topics that should show more or less than the rest.")]
        public Topic[] Topics = new Topic[0];

        [Tooltip("Used for every topic in a finished game. Development builds and the editor use the settings above.")]
        public LogLevel ReleaseLevel = LogLevel.Warning;

        private void OnValidate() => GameLog.Use(this);
    }
}
