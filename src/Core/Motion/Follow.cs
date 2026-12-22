using System;
using Groundwork.Foundation;

namespace Groundwork.Motion
{
    /// <summary>Simple ways to follow a target without a spring. They give the same result at any frame rate.</summary>
    public static class Follow
    {
        /// <summary>Closes half the gap in every half-life, so it is quick at first and then gentle. Good for cameras.</summary>
        public static float Smoothly(float current, float target, float halfLife, float deltaTime)
            => halfLife <= 0f ? target : MathUtil.Lerp(target, current, MathF.Pow(2f, -deltaTime / halfLife));

        /// <summary>Moves at a steady speed and stops exactly at the target.</summary>
        public static float Steadily(float current, float target, float speed, float deltaTime)
        {
            float step = speed * deltaTime;
            return Math.Abs(target - current) <= step ? target : current + Math.Sign(target - current) * step;
        }
    }
}
