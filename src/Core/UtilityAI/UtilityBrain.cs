using System;
using System.Collections.Generic;

namespace Groundwork.UtilityAI
{
    /// <summary>What an action scored in the last decision. Good for finding out why an agent did something.</summary>
    public readonly struct ActionScore
    {
        public readonly string Action;
        public readonly float Score;
        public ActionScore(string action, float score) { Action = action; Score = score; }
        public override string ToString() => $"{Action}={Score:0.00}";
    }

    /// <summary>
    /// Picks the most useful action and runs it until it ends or something better comes along. The action already running gets a
    /// small bonus, so an agent does not dither between two that are nearly equal.
    /// </summary>
    public sealed class UtilityBrain<TContext>
    {
        private readonly List<IUtilityAction<TContext>> _actions = new List<IUtilityAction<TContext>>();
        private readonly List<ActionScore> _lastScores = new List<ActionScore>();
        private int _ticksSinceDecision;

        public IUtilityAction<TContext>? Current { get; private set; }

        /// <summary>Multiplies the score of the running action when it is weighed against the others.</summary>
        public float Momentum { get; set; } = 1.25f;

        /// <summary>How many updates pass before a running action is weighed against the others again.</summary>
        public int RethinkInterval { get; set; } = 3;

        /// <summary>How to pick once every action has a score. By default the best one wins.</summary>
        public IActionChooser? Chooser { get; set; }

        public IReadOnlyList<ActionScore> LastScores => _lastScores;
        public IReadOnlyList<IUtilityAction<TContext>> Actions => _actions;

        /// <summary>Raised with the action before, if there was one, and the action now.</summary>
        public event Action<IUtilityAction<TContext>?, IUtilityAction<TContext>>? ActionChanged;

        public UtilityBrain() { }

        public UtilityBrain(params IUtilityAction<TContext>[] actions) => _actions.AddRange(actions);

        public UtilityBrain(IEnumerable<IUtilityAction<TContext>> actions) => _actions.AddRange(actions);

        public void Add(IUtilityAction<TContext> action) => _actions.Add(action);

        /// <summary>Makes the next update decide afresh, for example after being attacked.</summary>
        public void Interrupt() => _ticksSinceDecision = int.MaxValue / 2;

        /// <summary>Ends the running action. The next update decides afresh.</summary>
        public void Stop(TContext context)
        {
            var ended = Current;
            Current = null;
            ended?.OnExit(context);
        }

        public void Update(TContext context)
        {
            _ticksSinceDecision++;
            if (Current == null || _ticksSinceDecision >= RethinkInterval) Decide(context);

            var running = Current;
            if (running == null) return;
            // If the action itself called Stop, it has already ended.
            if (running.Execute(context) != ActionStatus.Running && ReferenceEquals(Current, running)) Stop(context);
        }

        private void Decide(TContext context)
        {
            _ticksSinceDecision = 0;
            _lastScores.Clear();
            foreach (var action in _actions)
            {
                float score = action.Score(context);
                if (ReferenceEquals(action, Current)) score *= Momentum;
                _lastScores.Add(new ActionScore(action.Name, score));
            }

            int choice = Chooser?.Choose(_lastScores) ?? Best();
            if (choice < 0 || ReferenceEquals(_actions[choice], Current)) return;

            var previous = Current;
            var next = _actions[choice];
            previous?.OnExit(context);
            Current = next;
            next.OnEnter(context);
            ActionChanged?.Invoke(previous, next);
        }

        /// <summary>The highest score above 0. The one added first wins a tie.</summary>
        private int Best()
        {
            int best = -1;
            float bestScore = 0f;
            for (int i = 0; i < _lastScores.Count; i++)
                if (_lastScores[i].Score > bestScore) { best = i; bestScore = _lastScores[i].Score; }
            return best;
        }
    }
}
