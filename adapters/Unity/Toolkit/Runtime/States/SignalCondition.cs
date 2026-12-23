using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Waits until something calls <see cref="Send"/>, such as the OnClick of a button or another script.</summary>
    [AddComponentMenu("Groundwork/States/Signal Condition")]
    public sealed class SignalCondition : Condition
    {
        private bool _isSent;

        public override bool IsMet => _isSent;
        public override void Begin() => _isSent = false;
        public void Send() => _isSent = true;
    }
}
