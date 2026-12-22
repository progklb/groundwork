using System;

namespace Groundwork.Timing
{
    /// <summary>
    /// Turns uneven frames into even steps, so that a simulation gives the same result on every computer.
    /// </summary>
    public sealed class FixedStep
    {
        private float _left;

        /// <summary>How long one step is.</summary>
        public float StepTime { get; }

        /// <summary>The most steps for one frame. After a long freeze the rest is dropped, so the game does not get stuck catching up.</summary>
        public int MaxSteps { get; }

        /// <summary>How far it is towards the next step, from 0 to 1. Use it to draw things between their last two positions.</summary>
        public float Progress => _left / StepTime;

        public FixedStep(float stepsPerSecond, int maxSteps = 8)
        {
            if (!(stepsPerSecond > 0f)) throw new ArgumentOutOfRangeException(nameof(stepsPerSecond), stepsPerSecond, "There has to be more than 0 steps a second.");
            if (maxSteps < 1) throw new ArgumentOutOfRangeException(nameof(maxSteps), maxSteps, "At least one step has to be allowed.");
            StepTime = 1f / stepsPerSecond;
            MaxSteps = maxSteps;
        }

        /// <summary>Adds a frame's time, and returns how many steps to run now.</summary>
        public int Update(float deltaTime)
        {
            _left += deltaTime;
            if (_left >= StepTime * (MaxSteps + 1)) _left = StepTime * MaxSteps;
            int steps = 0;
            while (_left >= StepTime) { _left -= StepTime; steps++; }
            return steps;
        }
    }
}
