using System;

namespace Groundwork.Timing
{
    /// <summary>Something that needs time before it can be used again, such as an attack or a dash. It starts out ready.</summary>
    public sealed class Cooldown
    {
        private float _duration;

        /// <summary>How long it takes. A change counts from the next use.</summary>
        public float Duration
        {
            get => _duration;
            set => _duration = value >= 0f ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "A cooldown cannot be shorter than 0.");
        }

        public float Remaining { get; private set; }
        public bool IsReady => Remaining <= 0f;

        public Cooldown(float duration) => Duration = duration;

        public void Update(float deltaTime) => Remaining = Math.Max(0f, Remaining - deltaTime);

        /// <summary>Uses it if it is ready, and returns whether it was.</summary>
        public bool TryUse()
        {
            if (!IsReady) return false;
            Remaining = Duration;
            return true;
        }

        /// <summary>Makes it ready at once.</summary>
        public void Reset() => Remaining = 0f;
    }
}
