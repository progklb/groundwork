using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Gives every <see cref="ClipPlayer"/> that enters this trigger another bank, until it leaves. Works in 2D and 3D.</summary>
    [AddComponentMenu("Groundwork/Audio/Clip Zone")]
    public sealed class ClipZone : MonoBehaviour
    {
        public ClipBank Bank;

        private void OnTriggerEnter(Collider other) => Enter(other);
        private void OnTriggerExit(Collider other) => Exit(other);
        private void OnTriggerEnter2D(Collider2D other) => Enter(other);
        private void OnTriggerExit2D(Collider2D other) => Exit(other);

        private void Enter(Component other) { if (other.TryGetComponent<ClipPlayer>(out var player)) player.Push(Bank); }
        private void Exit(Component other) { if (other.TryGetComponent<ClipPlayer>(out var player)) player.Remove(Bank); }
    }
}
