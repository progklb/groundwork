using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    [CustomPropertyDrawer(typeof(NoteAttribute))]
    internal sealed class NoteDrawer : DecoratorDrawer
    {
        private const float IconWidth = 40f, Gap = 4f;

        private NoteAttribute Note => (NoteAttribute)attribute;

        public override float GetHeight()
        {
            float width = EditorGUIUtility.currentViewWidth - IconWidth;
            float text = EditorStyles.helpBox.CalcHeight(new GUIContent(Note.Text), width);
            return Mathf.Max(text, EditorGUIUtility.singleLineHeight * 2f) + Gap;
        }

        public override void OnGUI(Rect position)
        {
            position.height -= Gap;
            EditorGUI.HelpBox(position, Note.Text, Note.IsWarning ? MessageType.Warning : MessageType.Info);
        }
    }
}
