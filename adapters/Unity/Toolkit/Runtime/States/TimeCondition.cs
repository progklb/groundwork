using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Waits for some time.</summary>
    [AddComponentMenu("Groundwork/States/Time Condition")]
    public sealed class TimeCondition : Condition
    {
        [Min(0f)] public float Seconds = 1f;

        private float _start;

        public override bool IsMet => Time.time - _start >= Seconds;
        public override void Begin() => _start = Time.time;
    }
}
