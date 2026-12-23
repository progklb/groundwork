using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Sets a bool of an Animator while this object is active. Put it on a <see cref="StateNode"/> to play an animation during
    /// that state.
    /// </summary>
    [AddComponentMenu("Groundwork/States/Animator Bool")]
    public sealed class AnimatorBool : MonoBehaviour
    {
        public Animator Animator;
        [Tooltip("The name of the parameter in the Animator.")]
        public string Parameter = "";
        public bool ValueAtStart = true;
        public bool ValueAtEnd;

        private void OnEnable() => Set(ValueAtStart);
        private void OnDisable() => Set(ValueAtEnd);

        // The Animator can be gone or switched off already when a scene closes.
        private void Set(bool value) { if (Animator != null && Animator.isActiveAndEnabled) Animator.SetBool(Parameter, value); }
    }
}
