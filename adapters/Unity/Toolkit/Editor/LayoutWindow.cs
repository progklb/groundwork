using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Puts the selected objects in rows, starting from the first one.</summary>
    internal sealed class LayoutWindow : EditorWindow
    {
        private int _perRow = 5;
        private Vector2 _spacing = new Vector2(2.5f, 2.5f);
        private bool _isFlat;

        [MenuItem("Tools/Groundwork/Layout")]
        private static void Open() => GetWindow<LayoutWindow>("Layout");

        private void OnGUI()
        {
            _perRow = Mathf.Max(1, EditorGUILayout.IntField("Per row", _perRow));
            _spacing = EditorGUILayout.Vector2Field("Spacing", _spacing);
            _isFlat = EditorGUILayout.Toggle(new GUIContent("2D", "Rows go down along Y instead of back along Z."), _isFlat);

            // In the order of the hierarchy, because a selection has no order that anyone can see.
            var selected = Selection.transforms.OrderBy(t => t.GetSiblingIndex()).ToArray();
            using (new EditorGUI.DisabledScope(selected.Length < 2))
                if (GUILayout.Button($"Lay out {selected.Length} objects")) Apply(selected);
        }

        private void Apply(Transform[] objects)
        {
            Undo.RecordObjects(objects, "Layout");
            var start = objects[0].position;
            for (int i = 0; i < objects.Length; i++)
            {
                float across = i % _perRow * _spacing.x, down = i / _perRow * -_spacing.y;
                objects[i].position = start + (_isFlat ? new Vector3(across, down, 0f) : new Vector3(across, 0f, down));
            }
        }
    }
}
