using System;
using System.Collections.Generic;

namespace Groundwork.UtilityAI
{
    public enum ActionStatus { Running, Succeeded, Failed }

    /// <summary>Something an agent can decide to do. It may take many updates.</summary>
    public interface IUtilityAction<in TContext>
    {
        string Name { get; }

        /// <summary>How useful this is now, usually from 0 to 1. Zero means it is not possible.</summary>
        float Score(TContext context);

        void OnEnter(TContext context);
        ActionStatus Execute(TContext context);
        void OnExit(TContext context);
    }

    /// <summary>
    /// An action whose usefulness is its considerations multiplied together, so any one of them can rule it out.
    /// The result is then raised a little to make up for having many, because each one below 1 pulls it down.
    /// </summary>
    public abstract class UtilityAction<TContext> : IUtilityAction<TContext>
    {
        /// <summary>Rules, not state, so they are left out of saves. A subclass always sets them up in its constructor.</summary>
        [NonSerialized] private readonly List<IConsideration<TContext>> _considerations = new List<IConsideration<TContext>>();

        public abstract string Name { get; }

        /// <summary>Makes the whole action more or less attractive.</summary>
        public float Weight { get; set; } = 1f;

        public IReadOnlyList<IConsideration<TContext>> Considerations => _considerations;

        protected UtilityAction<TContext> Consider(IConsideration<TContext> consideration)
        {
            _considerations.Add(consideration);
            return this;
        }

        protected UtilityAction<TContext> Consider(string name, Func<TContext, float> input, ResponseCurve curve)
            => Consider(new Consideration<TContext>(name, input, curve));

        protected UtilityAction<TContext> Consider(string name, Func<TContext, float> input)
            => Consider(new Consideration<TContext>(name, input));

        /// <summary>A cheap check made before any scoring.</summary>
        protected virtual bool IsAvailable(TContext context) => true;

        /// <summary>
        /// A last multiplier for effects that cut across everything else, such as losing interest for a while after
        /// failing, so that an agent does not try the impossible forever.
        /// </summary>
        protected virtual float Modifier(TContext context) => 1f;

        public float Score(TContext context)
        {
            if (!IsAvailable(context)) return 0f;
            if (_considerations.Count == 0) return Weight * Modifier(context);

            float score = 1f;
            foreach (var c in _considerations)
            {
                float s = c.Score(context);
                if (s <= 0f) return 0f;
                score *= s;
            }
            // The compensation factor from Dave Mark's "Building a Better Centaur".
            float modFactor = 1f - 1f / _considerations.Count;
            float makeUp = (1f - score) * modFactor;
            score += makeUp * score;
            return score * Weight * Modifier(context);
        }

        public virtual void OnEnter(TContext context) { }
        public abstract ActionStatus Execute(TContext context);
        public virtual void OnExit(TContext context) { }

        public override string ToString() => Name;
    }

    /// <summary>An action written in place, for when a class of its own would be too much. It cannot be saved.</summary>
    public sealed class QuickAction<TContext> : UtilityAction<TContext>
    {
        private readonly Func<TContext, ActionStatus> _execute;

        public override string Name { get; }

        public QuickAction(string name, Func<TContext, ActionStatus> execute, float weight = 1f)
        {
            Name = name;
            Weight = weight;
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        }

        /// <summary>Adds a reason to do this.</summary>
        public QuickAction<TContext> Because(string name, Func<TContext, float> input, ResponseCurve curve)
        {
            Consider(name, input, curve);
            return this;
        }

        /// <inheritdoc cref="Because(string, Func{TContext, float}, ResponseCurve)"/>
        public QuickAction<TContext> Because(string name, Func<TContext, float> input) => Because(name, input, ResponseCurve.Linear);

        /// <summary>Rules this out unless the condition holds.</summary>
        public QuickAction<TContext> OnlyIf(string name, Func<TContext, bool> condition) => Because(name, c => condition(c) ? 1f : 0f);

        public override ActionStatus Execute(TContext context) => _execute(context);
    }
}
