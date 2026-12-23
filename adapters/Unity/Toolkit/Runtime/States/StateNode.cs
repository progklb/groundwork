using System;
using UnityEngine;
using UnityEngine.Events;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>One state of a <see cref="StateGraph"/>. Its game object, and everything under it, is only active during this state.</summary>
    [AddComponentMenu("Groundwork/States/State Node"), DisallowMultipleComponent]
    public sealed class StateNode : MonoBehaviour
    {
        /// <summary>A way out of the state.</summary>
        [Serializable]
        public sealed class Exit
        {
            [Tooltip("Leave this empty to stop the graph.")]
            public StateNode To;

            [Tooltip("Without any conditions it goes on at once.")]
            public Condition[] When = new Condition[0];

            [Tooltip("Waits for all the conditions. Otherwise one is enough.")]
            public bool NeedsAll = true;

            internal bool IsOpen()
            {
                foreach (var condition in When)
                    if (condition.IsMet != NeedsAll) return !NeedsAll;
                return NeedsAll || When.Length == 0;
            }
        }

        [Tooltip("The first one that is open is taken.")]
        public Exit[] Exits = new Exit[0];

        public UnityEvent Entered = new UnityEvent();
        public UnityEvent Left = new UnityEvent();

        internal void Enter()
        {
            gameObject.SetActive(true);
            foreach (var exit in Exits)
                foreach (var condition in exit.When)
                    if (condition != null) condition.Begin();
            Entered.Invoke();
        }

        internal void Leave()
        {
            Left.Invoke();
            gameObject.SetActive(false);
        }
    }
}
