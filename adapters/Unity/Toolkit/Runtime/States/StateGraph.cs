using System;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// A state machine to build in the Inspector, without code. Each state is a <see cref="StateNode"/> on a child object,
    /// and only the object of the current state is active. In code, use Groundwork.StateMachine directly.
    /// </summary>
    [AddComponentMenu("Groundwork/States/State Graph")]
    public sealed class StateGraph : MonoBehaviour
    {
        public StateNode First;
        public bool StartsByItself = true;

        private StateMachine.StateMachine<StateNode, StateGraph> _machine;

        /// <summary>Raised with the state before and the state now.</summary>
        public event Action<StateNode, StateNode> Changed;

        public bool IsRunning { get; private set; }

        /// <summary>The state it is in, or null when it is not running.</summary>
        public StateNode Current => IsRunning ? _machine.Current : null;

        public void Run()
        {
            if (IsRunning) return;
            if (First == null) { Debug.LogError($"{name} doesn't know its first state.", this); return; }
            _machine = Build();
            IsRunning = true;
            _machine.Update(this, 0f);
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;
            _machine.Stop(this);
        }

        /// <summary>Goes to a state right now, whatever the exits say. A button can call this.</summary>
        public void Go(StateNode next) { if (IsRunning && next != null) _machine.GoTo(next, this); }

        private StateMachine.StateMachine<StateNode, StateGraph> Build()
        {
            var machine = new StateMachine.StateMachine<StateNode, StateGraph>(First);
            foreach (var node in GetComponentsInChildren<StateNode>(true))
            {
                if (node.GetComponentInParent<StateGraph>(true) != this) continue; // it belongs to a graph further down
                node.gameObject.SetActive(false);
                var rules = machine.In(node).OnEnter(_ => node.Enter()).OnExit(_ => node.Leave());
                foreach (var exit in node.Exits)
                {
                    if (Array.Exists(exit.When, condition => condition == null))
                    {
                        Debug.LogError($"{node.name} has an exit with an empty condition, so that exit stays closed.", node);
                        continue;
                    }
                    if (exit.To != null) rules.GoTo(exit.To, _ => exit.IsOpen());
                    else rules.OnUpdate((graph, _) => { if (exit.IsOpen()) graph.Stop(); });
                }
            }
            machine.Changed += (before, now) => Changed?.Invoke(before, now);
            return machine;
        }

        private void Start() { if (StartsByItself) Run(); }
        private void Update() { if (IsRunning) _machine.Update(this, Time.deltaTime); }
        private void OnDisable() => Stop();
    }
}
