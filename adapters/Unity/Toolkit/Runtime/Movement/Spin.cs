using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Turns something steadily, on the spot or in a circle around something else.</summary>
    [AddComponentMenu("Groundwork/Movement/Spin")]
    public sealed class Spin : MonoBehaviour
    {
        public Vector3 Axis = Vector3.up;
        public float TurnsPerSecond = 0.25f;

        [Tooltip("Leave this empty to turn on the spot.")]
        public Transform Around;

        private void Update()
            => transform.RotateAround(Around != null ? Around.position : transform.position, Axis, 360f * TurnsPerSecond * Time.deltaTime);
    }
}
