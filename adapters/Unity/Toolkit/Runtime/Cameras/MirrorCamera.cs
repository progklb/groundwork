using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>
    /// Copies the movements of another camera, but larger or smaller. With a factor below 1 it makes a background that drifts
    /// slowly behind the scene. A factor of 0 leaves that axis alone.
    /// </summary>
    [AddComponentMenu("Groundwork/Cameras/Mirror Camera"), RequireComponent(typeof(Camera)), DefaultExecutionOrder(100)]
    public sealed class MirrorCamera : MonoBehaviour
    {
        public Camera Source;
        public Vector3 MoveFactor = Vector3.one;
        public Vector3 TurnFactor = Vector3.one;
        [Tooltip("Only works when both cameras are orthographic, or both are perspective.")]
        public float ZoomFactor = 1f;

        private Camera _camera;
        private Pose _start, _sourceStart;
        private float _zoom, _sourceZoom;

        private void Start()
        {
            _camera = GetComponent<Camera>();
            if (Source == null) { enabled = false; return; }
            _start = new Pose(transform.position, transform.rotation);
            _sourceStart = new Pose(Source.transform.position, Source.transform.rotation);
            _zoom = Zoom(_camera);
            _sourceZoom = Zoom(Source);
        }

        // Runs after FollowTarget, which moves the source in LateUpdate too.
        private void LateUpdate()
        {
            if (Source == null) return;
            var moved = Vector3.Scale(Source.transform.position - _sourceStart.position, MoveFactor);
            Vector3 from = _sourceStart.rotation.eulerAngles, to = Source.transform.eulerAngles;
            // The short way round.
            var turned = Vector3.Scale(new Vector3(Mathf.DeltaAngle(from.x, to.x), Mathf.DeltaAngle(from.y, to.y), Mathf.DeltaAngle(from.z, to.z)), TurnFactor);
            transform.SetPositionAndRotation(_start.position + moved, _start.rotation * Quaternion.Euler(turned));

            if (ZoomFactor == 0f || _camera.orthographic != Source.orthographic) return;
            float zoom = _zoom + (Zoom(Source) - _sourceZoom) * ZoomFactor;
            if (_camera.orthographic) _camera.orthographicSize = zoom; else _camera.fieldOfView = zoom;
        }

        private static float Zoom(Camera camera) => camera.orthographic ? camera.orthographicSize : camera.fieldOfView;
    }
}
