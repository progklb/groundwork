using System;
using System.Collections.Generic;

namespace Groundwork.StateMachine
{
    /// <summary>
    /// Keeps track of the one state something is in, such as patrolling, chasing or fleeing, and moves it on when the rules say so.
    /// </summary>
    /// <typeparam name="TState">What tells states apart, usually an enum.</typeparam>
    /// <typeparam name="TContext">What the states work on, such as the guard.</typeparam>
    public sealed class StateMachine<TState, TContext> : IState<TContext> where TState : notnull
    {
        // Rules, not state, so they are left out of saves.
        [NonSerialized] private readonly Dictionary<TState, StateRules<TState, TContext>> _states = new Dictionary<TState, StateRules<TState, TContext>>();
        [NonSerialized] private readonly StateRules<TState, TContext> _any = new StateRules<TState, TContext>();
        [NonSerialized] private bool _isLeaving;

        private readonly TState _initial;
        private int _visits;

        public TState Current { get; private set; }

        /// <summary>How long it has been in this state, in the same unit as the updates.</summary>
        public float TimeInState { get; private set; }

        /// <summary>False until the first update, and after <see cref="Stop"/>.</summary>
        public bool IsRunning { get; private set; }

        /// <summary>Raised after each change with the state before and the state now, once the new state has been entered.</summary>
        public event Action<TState, TState>? Changed;

        public StateMachine(TState initial)
        {
            _initial = initial;
            Current = initial;
        }

        /// <summary>The rules of one state. Call it again to add more.</summary>
        public StateRules<TState, TContext> In(TState state)
        {
            if (!_states.TryGetValue(state, out var rules)) _states[state] = rules = new StateRules<TState, TContext>();
            return rules;
        }

        /// <summary>Moves on from every state when the condition holds, such as dying. It goes before the rules of the state itself.</summary>
        public StateMachine<TState, TContext> FromAny(TState next, Func<TContext, bool> when)
        {
            _any.GoTo(next, when);
            return this;
        }

        /// <summary>
        /// Moves on if a rule says so, at most once, and then runs the state it is in. The first update enters the first state.
        /// </summary>
        public void Update(TContext context, float deltaTime)
        {
            if (!IsRunning) Start(context);
            TimeInState += deltaTime;
            if (FindNext(context, out var next)) GoTo(next, context);

            int visit = _visits;
            foreach (var action in In(Current).Updates)
            {
                action(context, deltaTime);
                if (!IsRunning || visit != _visits) return; // it moved to another state
            }
        }

        /// <summary>Moves to a state right now, whatever the rules say. Going to the current state enters it again.</summary>
        public void GoTo(TState next, TContext context)
        {
            if (_isLeaving) throw new InvalidOperationException($"It is already leaving '{Current}', so OnExit cannot send it to '{next}'.");
            var previous = Current;
            Leave(context);
            Begin(next, context);
            Changed?.Invoke(previous, next);
        }

        /// <summary>Leaves the current state. The next update starts from the first state again.</summary>
        public void Stop(TContext context)
        {
            Leave(context);
            Current = _initial;
            TimeInState = 0f;
        }

        /// <summary>Picks up in a state without entering it, for example after loading a game.</summary>
        public void Resume(TState state, float timeInState = 0f)
        {
            Current = state;
            TimeInState = timeInState;
            IsRunning = true;
            _visits++;
        }

        void IState<TContext>.Enter(TContext context) => Start(context);
        void IState<TContext>.Exit(TContext context) => Stop(context);

        private void Start(TContext context) => Begin(_initial, context);

        private void Begin(TState state, TContext context)
        {
            Resume(state);
            In(state).Enter(context);
        }

        private void Leave(TContext context)
        {
            if (!IsRunning) return;
            _isLeaving = true;
            try { In(Current).Leave(context); }
            finally { _isLeaving = false; }
            IsRunning = false;
        }

        private bool FindNext(TContext context, out TState next)
        {
            foreach (var exit in _any.Exits)
                if (!Is(exit.To) && exit.When(context, TimeInState)) { next = exit.To; return true; }
            foreach (var exit in In(Current).Exits)
                if (exit.When(context, TimeInState)) { next = exit.To; return true; }
            next = Current;
            return false;
        }

        private bool Is(TState state) => EqualityComparer<TState>.Default.Equals(state, Current);
    }
}
