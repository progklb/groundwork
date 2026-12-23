using System;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Tells other objects about the collisions and triggers of this one, so they don't need a script on it.</summary>
    [AddComponentMenu("Groundwork/Events/Collision Events")]
    public sealed class CollisionEvents : MonoBehaviour
    {
        public event Action<Collision> Hit, HitEnded;
        public event Action<Collider> Entered, Left;

        private void OnCollisionEnter(Collision collision) => Hit?.Invoke(collision);
        private void OnCollisionExit(Collision collision) => HitEnded?.Invoke(collision);
        private void OnTriggerEnter(Collider other) => Entered?.Invoke(other);
        private void OnTriggerExit(Collider other) => Left?.Invoke(other);
    }
}
