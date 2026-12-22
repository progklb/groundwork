using System;
using Groundwork.Foundation;

namespace Groundwork.Motion
{
    /// <summary>Moves a number from one value to another in a set time. For a colour or a position, use <see cref="Progress"/> to blend.</summary>
    public sealed class Tween
    {
        private readonly Func<float, float> _ease;

        public float From { get; }
        public float To { get; }
        public float Duration { get; }
        public float Elapsed { get; private set; }

        /// <param name="from">The first value.</param>
        /// <param name="to">The last value.</param>
        /// <param name="duration">How long it takes. With 0 it is there at once.</param>
        /// <param name="ease">How it gets there, such as <see cref="Ease.OutBack"/>. The default is <see cref="Ease.InOutQuad"/>.</param>
        public Tween(float from, float to, float duration, Func<float, float>? ease = null)
        {
            if (!(duration >= 0f)) throw new ArgumentOutOfRangeException(nameof(duration), duration, "A tween cannot be shorter than 0.");
            From = from;
            To = to;
            Duration = duration;
            _ease = ease ?? Ease.InOutQuad;
        }

        public bool IsDone => Elapsed >= Duration;

        /// <summary>How far along it is with easing, where 0 is the start and 1 the end. Some easings go past them.</summary>
        public float Progress => IsDone ? 1f : _ease(Elapsed / Duration);

        public float Value => IsDone ? To : MathUtil.Lerp(From, To, Progress);

        /// <summary>Lets time pass, and returns the value.</summary>
        public float Update(float deltaTime)
        {
            Elapsed = Math.Min(Duration, Elapsed + deltaTime);
            return Value;
        }

        public void Restart() => Elapsed = 0f;
    }
}
