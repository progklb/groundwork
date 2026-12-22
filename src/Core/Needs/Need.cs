using System;
using Groundwork.Foundation;

namespace Groundwork.Needs
{
    /// <summary>How one individual's need stands, from 0 (desperate) to 1 (satisfied).</summary>
    public sealed class Need
    {
        /// <summary>Added to the urgency of a critical need, so that it wins over one that is merely low.</summary>
        private const float CriticalUrgency = 0.25f;

        public NeedDefinition Definition { get; }
        public float Satisfaction { get; private set; }

        /// <summary>Makes this individual's need run down faster or slower than usual.</summary>
        public float DecayMultiplier { get; set; } = 1f;

        public Need(NeedDefinition definition, float initial = 1f)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Satisfaction = MathUtil.Clamp01(initial);
        }

        public bool IsCritical => Satisfaction <= Definition.CriticalThreshold;

        /// <summary>
        /// From 0 to 1. It rises slowly at first and then fast, so a desperate need outweighs several mild ones.
        /// </summary>
        public float Urgency
        {
            get
            {
                float lack = 1f - Satisfaction;
                float urgency = lack * lack;
                return IsCritical ? MathF.Min(1f, urgency + CriticalUrgency) : urgency;
            }
        }

        /// <summary>Lets time pass.</summary>
        public void Decay(float time, float extraMultiplier = 1f)
            => Satisfaction = MathUtil.Clamp01(Satisfaction - Definition.DecayRate * DecayMultiplier * extraMultiplier * time);

        /// <summary>Meets some of the need. A negative amount makes it worse.</summary>
        public void Satisfy(float amount) => Satisfaction = MathUtil.Clamp01(Satisfaction + amount);

        public void Set(float value) => Satisfaction = MathUtil.Clamp01(value);

        public override string ToString() => $"{Definition.DisplayName}: {Satisfaction:P0}";
    }
}
