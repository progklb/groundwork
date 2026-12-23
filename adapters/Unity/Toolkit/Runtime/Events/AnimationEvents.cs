using System;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Passes on the events in an animation clip. Put it beside the Animator, and let the clip's events call <c>Receive</c>.
    /// Listeners find the clip's number, text or object in the event.
    /// </summary>
    [AddComponentMenu("Groundwork/Events/Animation Events")]
    public sealed class AnimationEvents : MonoBehaviour
    {
        public event Action<AnimationEvent> Received;

        public void Receive(AnimationEvent happened) => Received?.Invoke(happened);
    }
}
