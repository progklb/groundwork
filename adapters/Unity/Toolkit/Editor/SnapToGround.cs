using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Drops the selected objects onto whatever is below them. Unity's Shortcuts window can give it a key.</summary>
    internal static class SnapToGround
    {
        private const string Menu = "Tools/Groundwork/Snap To Ground";
        private const float Above = 1f, Reach = 1000f;

        [MenuItem(Menu, true)]
        private static bool CanSnap() => Selection.transforms.Length > 0;

        [MenuItem(Menu)]
        private static void Snap()
        {
            foreach (var item in Selection.transforms)
            {
                // From a little above, so that something sunk into the floor comes up again.
                var ground = Physics.RaycastAll(item.position + Vector3.up * Above, Vector3.down, Reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    .Where(hit => !hit.transform.IsChildOf(item)).OrderBy(hit => hit.distance).ToArray();
                if (ground.Length == 0) continue;
                Undo.RecordObject(item, "Snap To Ground");
                item.position = ground[0].point;
            }
        }
    }
}
