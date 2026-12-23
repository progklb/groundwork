using Groundwork.Motion;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Follows something smoothly, at the same pace on any frame rate. Made for cameras, but it can move anything.</summary>
    [AddComponentMenu("Groundwork/Cameras/Follow Target")]
    public sealed class FollowTarget : MonoBehaviour
    {
        public Transform Target;

        [Min(0f), Tooltip("Seconds it takes to close half the distance. 0 sticks to the target.")]
        public float HalfLife = 0.1f;

        [Tooltip("Keeps the distance to the target that it has at the start.")]
        public bool KeepsOffset = true;

        [Header("Axes")]
        public bool FollowsX = true;
        public bool FollowsY = true;
        [Tooltip("Switch this off for a 2D camera.")]
        public bool FollowsZ = true;

        private Vector3 _offset;

        /// <summary>Goes straight to the target, for example after it teleports.</summary>
        public void Snap() => Move(0f, 0f);

        private void Start() { if (KeepsOffset && Target != null) _offset = transform.position - Target.position; }

        // After everything else has moved, so it never trails a frame behind.
        private void LateUpdate() => Move(HalfLife, Time.deltaTime);

        private void Move(float halfLife, float deltaTime)
        {
            if (Target == null) return;
            Vector3 at = transform.position, goal = Target.position + _offset;
            if (FollowsX) at.x = Follow.Smoothly(at.x, goal.x, halfLife, deltaTime);
            if (FollowsY) at.y = Follow.Smoothly(at.y, goal.y, halfLife, deltaTime);
            if (FollowsZ) at.z = Follow.Smoothly(at.z, goal.z, halfLife, deltaTime);
            transform.position = at;
        }
    }
}
