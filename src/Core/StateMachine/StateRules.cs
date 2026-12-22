using System;
using System.Collections.Generic;

namespace Groundwork.StateMachine
{
    /// <summary>What one state does, and when it gives way to another. You get it from <see cref="StateMachine{TState, TContext}.In"/>.</summary>
    public sealed class StateRules<TState, TContext> where TState : notnull
    {
        internal readonly struct Exit
        {
            public readonly TState To;
            public readonly Func<TContext, float, bool> When;
            public Exit(TState to, Func<TContext, float, bool> when) { To = to; When = when; }
        }

        private readonly List<Action<TContext>> _enter = new List<Action<TContext>>();
        private readonly List<Action<TContext, float>> _update = new List<Action<TContext, float>>();
        private readonly List<Action<TContext>> _exit = new List<Action<TContext>>();
        private readonly List<Exit> _exits = new List<Exit>();

        // Lists rather than read-only views, because walking through a view every frame creates garbage.
        internal List<Exit> Exits => _exits;
        internal List<Action<TContext, float>> Updates => _update;

        internal StateRules() { }

        public StateRules<TState, TContext> OnEnter(Action<TContext> action) { _enter.Add(action); return this; }
        public StateRules<TState, TContext> OnUpdate(Action<TContext, float> action) { _update.Add(action); return this; }
        public StateRules<TState, TContext> OnExit(Action<TContext> action) { _exit.Add(action); return this; }

        /// <summary>Runs a state written as a class, or another state machine, for as long as this state lasts.</summary>
        public StateRules<TState, TContext> Run(IState<TContext> state) => OnEnter(state.Enter).OnUpdate(state.Update).OnExit(state.Exit);

        /// <summary>Moves on as soon as the condition holds. When several do, the first one added wins.</summary>
        public StateRules<TState, TContext> GoTo(TState next, Func<TContext, bool> when)
        {
            if (when == null) throw new ArgumentNullException(nameof(when));
            _exits.Add(new Exit(next, (context, _) => when(context)));
            return this;
        }

        /// <summary>Moves on after some time in this state.</summary>
        public StateRules<TState, TContext> GoToAfter(TState next, float time)
        {
            _exits.Add(new Exit(next, (_, timeInState) => timeInState >= time));
            return this;
        }

        internal void Enter(TContext context) { foreach (var action in _enter) action(context); }
        internal void Leave(TContext context) { foreach (var action in _exit) action(context); }
    }
}
