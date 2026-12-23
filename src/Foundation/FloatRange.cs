using System;

namespace Groundwork.Foundation
{
    /// <summary>Everything from one number to another, such as a pitch from 0.9 to 1.1. Unity can show it in the Inspector.</summary>
    [Serializable]
    public struct FloatRange : IEquatable<FloatRange>
    {
        public float Min;
        public float Max;

        public FloatRange(float min, float max)
        {
            if (!(min <= max)) throw new ArgumentException($"The range starts at {min}, which is not below its end, {max}.", nameof(min));
            Min = min; Max = max;
        }

        public readonly float Length => Max - Min;
        public readonly float Middle => (Min + Max) / 2f;

        /// <summary>Whether a value is in the range. Both ends count.</summary>
        public readonly bool Contains(float value) => value >= Min && value <= Max;

        /// <summary>The value itself, or the nearest end when it lies outside.</summary>
        public readonly float Clamp(float value) => MathUtil.Clamp(value, Min, Max);

        /// <summary>The value some way along the range, where 0 is the start and 1 is the end.</summary>
        public readonly float At(float progress) => MathUtil.Lerp(Min, Max, progress);

        public readonly float Pick(Rng rng) => rng.Range(Min, Max);

        public readonly bool Equals(FloatRange other) => Min.Equals(other.Min) && Max.Equals(other.Max);
        public override readonly bool Equals(object? obj) => obj is FloatRange other && Equals(other);
        public override readonly int GetHashCode() => HashCode.Combine(Min, Max);
        public static bool operator ==(FloatRange a, FloatRange b) => a.Equals(b);
        public static bool operator !=(FloatRange a, FloatRange b) => !a.Equals(b);
        public override readonly string ToString() => $"{Min} to {Max}";
    }
}
