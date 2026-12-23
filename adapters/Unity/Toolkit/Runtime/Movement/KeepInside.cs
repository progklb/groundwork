using Groundwork.Motion;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Keeps something within an area, such as a camera on a map. It can stop hard at the edge, or give a little and slide back.</summary>
    [AddComponentMenu("Groundwork/Movement/Keep Inside"), DefaultExecutionOrder(50)]
    public sealed class KeepInside : MonoBehaviour
    {
        public Bounds Area = new Bounds(Vector3.zero, Vector3.one * 10f);

        [Min(0f), Tooltip("How far past the edge it can go before it stops hard.")]
        public float Give;

        [Min(0f), Tooltip("Seconds it takes to slide half the way back.")]
        public float HalfLife = 0.08f;

        public bool IsInside => Area.Contains(transform.position);

        private void LateUpdate()
        {
            var at = transform.position;
            for (int axis = 0; axis < 3; axis++)
            {
                float edge = Mathf.Clamp(at[axis], Area.min[axis], Area.max[axis]);
                at[axis] = Follow.Smoothly(Mathf.Clamp(at[axis], edge - Give, edge + Give), edge, HalfLife, Time.deltaTime);
            }
            transform.position = at;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(Area.center, Area.size);
        }
    }
}
