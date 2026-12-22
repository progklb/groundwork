using System;

namespace Groundwork.Motion
{
    /// <summary>
    /// A damped spring. It follows a target with some bounce, and you can push it by adding to its velocity. Use one for each number
    /// that moves. It is a struct that changes, so keep it in a field and not in a property.
    /// </summary>
    public struct Spring
    {
        public float Value, Velocity;

        public Spring(float value) { Value = value; Velocity = 0f; }

        /// <summary>Moves towards the target.</summary>
        /// <param name="target">Where it wants to be.</param>
        /// <param name="stiffness">How hard it pulls. About 170 is snappy.</param>
        /// <param name="damping">How quickly it settles. About 11 leaves some wobble.</param>
        /// <param name="deltaTime">The time that has passed, in seconds.</param>
        public void Update(float target, float stiffness, float damping, float deltaTime)
        {
            // Long frames are cut into shorter steps, which keeps it stable.
            int steps = Math.Min(4, Math.Max(1, (int)Math.Ceiling(deltaTime / Math.Max(Math.Min(deltaTime, 1f / 60f), 1e-4f))));
            float step = deltaTime / steps;
            for (int i = 0; i < steps; i++)
            {
                Velocity += (target - Value) * stiffness * step;
                Velocity *= (float)Math.Exp(-damping * step);
                Value += Velocity * step;
            }
        }

        /// <summary>True when it has all but stopped at the target.</summary>
        public bool IsSettled(float target, float tolerance = 0.001f) => Math.Abs(target - Value) < tolerance && Math.Abs(Velocity) < tolerance;
    }
}
