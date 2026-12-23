using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Puts the selected objects in rows or columns, for example to compare models side by side.</summary>
    internal sealed class LayoutWindow : EditorWindow
    {
        private enum Direction { Rows, Columns }

        private Direction _fill;
        private int _perLine = 5;
        private Vector2 _spacing = new Vector2(2.5f, 2.5f);
        private bool _isFlat;
        private bool _hasOwnStart;
        private Vector3 _start;

        [MenuItem("Tools/Groundwork/Layout")]
        private static void Open() => GetWindow<LayoutWindow>("Layout");

        private void OnGUI()
        {
            // In the order of the hierarchy, because a selection has no order that anyone can see.
            var selected = Selection.transforms.OrderBy(t => t.GetSiblingIndex()).ToArray();

            _fill = (Direction)EditorGUILayout.EnumPopup("Fill", _fill);
            _perLine = Mathf.Max(1, EditorGUILayout.IntField(_fill == Direction.Rows ? "Per row" : "Per column", _perLine));
            _spacing = EditorGUILayout.Vector2Field("Spacing", _spacing);
            _isFlat = EditorGUILayout.Toggle(new GUIContent("2D", "Goes down along Y instead of back along Z."), _isFlat);

            _hasOwnStart = EditorGUILayout.Toggle(new GUIContent("Own start", "Starts from a position you type, instead of from the first object."), _hasOwnStart);
            if (!_hasOwnStart && selected.Length > 0) _start = selected[0].position;
            using (new EditorGUI.DisabledScope(!_hasOwnStart)) _start = EditorGUILayout.Vector3Field("Start", _start);

            using (new EditorGUI.DisabledScope(selected.Length == 0))
                if (GUILayout.Button($"Lay out {selected.Length} objects")) Apply(selected);
        }

        private void OnSelectionChange() => Repaint();

        private void Apply(Transform[] objects)
        {
            Undo.RecordObjects(objects, "Layout");
            for (int i = 0; i < objects.Length; i++)
            {
                int along = i % _perLine, line = i / _perLine;
                float across = (_fill == Direction.Rows ? along : line) * _spacing.x;
                float down = (_fill == Direction.Rows ? line : along) * -_spacing.y;
                objects[i].position = _start + (_isFlat ? new Vector3(across, down, 0f) : new Vector3(across, 0f, down));
            }
        }
    }
}
