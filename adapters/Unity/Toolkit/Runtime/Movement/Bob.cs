using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Makes something float gently around its place, such as a pickup or a boat.</summary>
    [AddComponentMenu("Groundwork/Movement/Bob")]
    public sealed class Bob : MonoBehaviour
    {
        [Tooltip("How far it moves to each side, along each axis.")]
        public Vector3 Distance = new Vector3(0f, 0.2f, 0f);

        [Tooltip("Times per second, along each axis.")]
        public Vector3 Speed = new Vector3(0.3f, 0.5f, 0.4f);

        [Tooltip("Starts at a random moment, so that several of them don't move in step.")]
        public bool StartsAnywhere = true;

        private Vector3 _home, _phase;

        private void Start()
        {
            _home = transform.localPosition;
            if (StartsAnywhere) _phase = new Vector3(Random.value, Random.value, Random.value);
        }

        private void Update()
        {
            var at = Speed * Time.time + _phase;
            transform.localPosition = _home + new Vector3(Wave(at.x) * Distance.x, Wave(at.y) * Distance.y, Wave(at.z) * Distance.z);
        }

        private static float Wave(float turns) => Mathf.Sin(turns * 2f * Mathf.PI);
    }
}
