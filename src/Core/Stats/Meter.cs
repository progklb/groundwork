using System;

namespace Groundwork.Stats
{
    /// <summary>Something that is used up and refilled, such as health, mana, fuel or a shield. It stays between 0 and its maximum.</summary>
    public sealed class Meter
    {
        public float Current { get; private set; }
        public float Max { get; private set; }

        /// <summary>Raised with the value before and the value now.</summary>
        public event Action<float, float>? Changed;

        /// <summary>Raised each time it runs out.</summary>
        public event Action? Emptied;

        /// <summary>Makes a full meter.</summary>
        public Meter(float max) : this(max, max) { }

        public Meter(float max, float current)
        {
            Max = Check(max, nameof(max));
            Current = Math.Min(Max, Check(current, nameof(current)));
        }

        public bool IsEmpty => Current <= 0f;
        public bool IsFull => Current >= Max;

        /// <summary>From 0 to 1, for a bar on the screen.</summary>
        public float Fraction => Max > 0f ? Current / Max : 0f;

        /// <summary>Takes some away, and returns how much was really taken.</summary>
        public float Drain(float amount) => -Set(Current - Check(amount, nameof(amount)));

        /// <summary>Puts some back, and returns how much really fitted.</summary>
        public float Refill(float amount) => Set(Current + Check(amount, nameof(amount)));

        public void Fill() => Set(Max);

        /// <summary>Takes the whole amount, or nothing if there is too little. For spells and other costs.</summary>
        public bool TrySpend(float amount)
        {
            if (Check(amount, nameof(amount)) > Current) return false;
            Drain(amount);
            return true;
        }

        /// <summary>Changes the maximum, for example after going up a level.</summary>
        /// <param name="max">The new maximum.</param>
        /// <param name="keepFraction">Whether half full stays half full. Otherwise the amount stays the same where it fits.</param>
        public void SetMax(float max, bool keepFraction = false)
        {
            float fraction = Fraction;
            Max = Check(max, nameof(max));
            Set(keepFraction ? fraction * Max : Current);
        }

        private float Set(float value)
        {
            float before = Current;
            Current = Math.Min(Max, Math.Max(0f, value));
            float change = Current - before;
            if (change == 0f) return 0f;
            bool ranOut = IsEmpty;
            Changed?.Invoke(before, Current);
            if (ranOut) Emptied?.Invoke();
            return change;
        }

        private static float Check(float amount, string name)
            => amount >= 0f && !float.IsPositiveInfinity(amount) ? amount : throw new ArgumentOutOfRangeException(name, amount, "A meter only takes ordinary numbers from 0 up.");

        public override string ToString() => $"{Current:0.##}/{Max:0.##}";
    }
}
