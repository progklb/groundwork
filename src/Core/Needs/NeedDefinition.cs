using System;

namespace Groundwork.Needs
{
    /// <summary>
    /// One kind of need, such as hunger or fuel. Everyone shares the definition, and each has their own <see cref="Need"/>.
    /// Rates are for one unit of time, and the game decides whether that is a second, an hour or a turn.
    /// </summary>
    public sealed class NeedDefinition
    {
        public string Key { get; }
        public string DisplayName { get; }

        /// <summary>How much satisfaction is lost in one unit of time. A full need lasts 1 / this.</summary>
        public float DecayRate { get; }

        /// <summary>At or below this satisfaction the need is critical.</summary>
        public float CriticalThreshold { get; }

        /// <summary>Harm done in one unit of time while it is critical, in whatever the game counts health in.</summary>
        public float HarmRate { get; }

        /// <summary>How much this need matters beside the others.</summary>
        public float Weight { get; }

        public NeedDefinition(string key, string displayName, float decayRate, float criticalThreshold = 0.1f, float harmRate = 0f, float weight = 1f)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("A need needs a key.", nameof(key));
            Key = key;
            DisplayName = displayName;
            DecayRate = decayRate;
            CriticalThreshold = criticalThreshold;
            HarmRate = harmRate;
            Weight = weight;
        }

        public override string ToString() => DisplayName;
    }
}
