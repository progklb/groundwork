using System;

namespace Groundwork.Timing
{
    /// <summary>Counts up to a time, once or over and over.</summary>
    public sealed class Timer
    {
        public float Duration { get; }
        public bool Repeats { get; }
        public float Elapsed { get; private set; }

        /// <summary>True once a timer that does not repeat has finished.</summary>
        public bool IsDone => !Repeats && Elapsed >= Duration;

        /// <summary>From 0 to 1, for a progress bar.</summary>
        public float Progress => Elapsed / Duration;

        public float Remaining => Duration - Elapsed;

        public Timer(float duration, bool repeats = false)
        {
            if (!(duration > 0f)) throw new ArgumentOutOfRangeException(nameof(duration), duration, "A timer has to last longer than 0.");
            Duration = duration;
            Repeats = repeats;
        }

        /// <summary>
        /// Lets time pass, and returns how often it finished. That is 0 or 1, or more when it repeats and the step was long, so nothing
        /// is missed after a slow frame.
        /// </summary>
        public int Update(float deltaTime)
        {
            if (IsDone) return 0;
            Elapsed += deltaTime;
            if (Elapsed < Duration) return 0;
            if (!Repeats) { Elapsed = Duration; return 1; }
            int times = (int)(Elapsed / Duration);
            Elapsed = Math.Max(0f, Elapsed - times * Duration);
            return times;
        }

        public void Restart() => Elapsed = 0f;
    }
}
