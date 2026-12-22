using System;

namespace Groundwork.UtilityAI
{
    /// <summary>One reason for or against an action, such as "how hungry am I" or "how far is the food".</summary>
    public interface IConsideration<in TContext>
    {
        string Name { get; }

        /// <summary>From 0, which rules the action out, to 1.</summary>
        float Score(TContext context);
    }

    /// <summary>A reason made from a number between 0 and 1 and a curve that says how much it matters.</summary>
    public sealed class Consideration<TContext> : IConsideration<TContext>
    {
        private readonly Func<TContext, float> _input;
        private readonly ResponseCurve _curve;

        public string Name { get; }

        public Consideration(string name, Func<TContext, float> input, ResponseCurve curve)
        {
            Name = name;
            _input = input ?? throw new ArgumentNullException(nameof(input));
            _curve = curve;
        }

        public Consideration(string name, Func<TContext, float> input) : this(name, input, ResponseCurve.Linear) { }

        public float Score(TContext context) => _curve.Evaluate(_input(context));
    }
}
