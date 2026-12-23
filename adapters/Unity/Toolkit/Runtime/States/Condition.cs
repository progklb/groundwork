using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Something a <see cref="StateNode"/> can wait for. Derive from it to add your own.</summary>
    public abstract class Condition : MonoBehaviour
    {
        public abstract bool IsMet { get; }

        /// <summary>Called whenever a state that waits for this begins, to start afresh.</summary>
        public virtual void Begin() { }
    }
}
