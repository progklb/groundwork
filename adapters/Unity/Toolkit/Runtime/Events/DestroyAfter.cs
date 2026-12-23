using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Removes its game object after a while, such as an effect that has finished.</summary>
    [AddComponentMenu("Groundwork/Events/Destroy After")]
    public sealed class DestroyAfter : MonoBehaviour
    {
        [Min(0f)] public float Seconds = 1f;

        private void Start() => Destroy(gameObject, Seconds);
    }
}
