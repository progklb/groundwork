using System;
using Groundwork.Foundation;

namespace Groundwork.Motion
{
    /// <summary>
    /// Ways to get from 0 to 1. "In" starts slowly, "Out" ends slowly and "InOut" does both. What goes in is kept between 0 and 1.
    /// Back and Elastic shoot past the end on purpose.
    /// </summary>
    public static class Ease
    {
        private const float Overshoot = 1.70158f;

        public static float Linear(float t) => MathUtil.Clamp01(t);

        public static float InQuad(float t) { t = MathUtil.Clamp01(t); return t * t; }
        public static float OutQuad(float t) => 1f - InQuad(1f - t);
        public static float InOutQuad(float t) => t < 0.5f ? InQuad(t * 2f) / 2f : 1f - InQuad((1f - t) * 2f) / 2f;

        public static float InCubic(float t) { t = MathUtil.Clamp01(t); return t * t * t; }
        public static float OutCubic(float t) { float u = 1f - MathUtil.Clamp01(t); return 1f - u * u * u; }
        public static float InOutCubic(float t) => t < 0.5f ? InCubic(t * 2f) / 2f : 1f - InCubic((1f - t) * 2f) / 2f;

        public static float InSine(float t) => 1f - MathF.Cos(MathUtil.Clamp01(t) * MathF.PI / 2f);
        public static float OutSine(float t) => 1f - InSine(1f - t);
        public static float InOutSine(float t) => t < 0.5f ? InSine(t * 2f) / 2f : 1f - InSine((1f - t) * 2f) / 2f;

        public static float InBack(float t) => 1f - OutBack(1f - t);
        /// <summary>Shoots a little past the end and comes back. Good for things that pop up.</summary>
        public static float OutBack(float t)
        {
            float u = MathUtil.Clamp01(t) - 1f;
            return 1f + (Overshoot + 1f) * u * u * u + Overshoot * u * u;
        }

        /// <summary>Wobbles around the end like a plucked string.</summary>
        public static float OutElastic(float t)
        {
            t = MathUtil.Clamp01(t);
            if (t == 0f || t == 1f) return t;
            return MathF.Pow(2f, -10f * t) * MathF.Sin((t * 10f - 0.75f) * 2f * MathF.PI / 3f) + 1f;
        }

        /// <summary>Drops and bounces like a ball.</summary>
        public static float OutBounce(float t)
        {
            const float strength = 7.5625f, width = 2.75f;
            t = MathUtil.Clamp01(t);
            if (t < 1f / width) return strength * t * t;
            if (t < 2f / width) { t -= 1.5f / width; return strength * t * t + 0.75f; }
            if (t < 2.5f / width) { t -= 2.25f / width; return strength * t * t + 0.9375f; }
            t -= 2.625f / width;
            return strength * t * t + 0.984375f;
        }
    }
}
