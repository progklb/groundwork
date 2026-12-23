using Groundwork.Foundation;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Shows a <see cref="FloatRange"/> on one line, and keeps its end from going below its start.</summary>
    [CustomPropertyDrawer(typeof(FloatRange))]
    internal sealed class FloatRangeDrawer : PropertyDrawer
    {
        private const float LabelWidth = 30f, Gap = 6f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) => EditorGUIUtility.singleLineHeight;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty min = property.FindPropertyRelative(nameof(FloatRange.Min)), max = property.FindPropertyRelative(nameof(FloatRange.Max));
            label = EditorGUI.BeginProperty(position, label, property);
            position = EditorGUI.PrefixLabel(position, label);
            float labelWidth = EditorGUIUtility.labelWidth;
            int indent = EditorGUI.indentLevel;
            EditorGUIUtility.labelWidth = LabelWidth;
            EditorGUI.indentLevel = 0;

            // Delayed, so that a half-typed number doesn't push the other end along.
            position.width = (position.width - Gap) / 2f;
            EditorGUI.BeginChangeCheck();
            float from = EditorGUI.DelayedFloatField(position, "Min", min.floatValue);
            if (EditorGUI.EndChangeCheck()) { min.floatValue = from; max.floatValue = Mathf.Max(from, max.floatValue); }

            position.x += position.width + Gap;
            EditorGUI.BeginChangeCheck();
            float to = EditorGUI.DelayedFloatField(position, "Max", max.floatValue);
            if (EditorGUI.EndChangeCheck()) { max.floatValue = to; min.floatValue = Mathf.Min(to, min.floatValue); }

            EditorGUIUtility.labelWidth = labelWidth;
            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }
}
