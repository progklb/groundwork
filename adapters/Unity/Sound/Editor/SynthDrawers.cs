using System;
using System.ComponentModel;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Groundwork.Sound.Unity.Editor
{
    /// <summary>
    /// Draws a type whose fields carry the ordinary .NET [Category] and [Description] attributes, as headings and tooltips.
    /// Library code can't use Unity's own [Header] and [Tooltip].
    /// </summary>
    public abstract class DescribedDrawer : PropertyDrawer
    {
        const float HeadingSpace = 8f;

        protected abstract Type Described { get; }

        /// <summary>Whether a number is a share from 0 to 1, and so gets a slider.</summary>
        protected virtual bool IsShare(string field) => false;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight;
            if (!property.isExpanded) return height;
            ForEachChild(property, child =>
            {
                if (Heading(child.name) != null) height += HeadingSpace + EditorGUIUtility.singleLineHeight;
                height += EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(child, true);
            });
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            property.isExpanded = EditorGUI.Foldout(line, property.isExpanded, label, true);
            if (!property.isExpanded) return;
            EditorGUI.indentLevel++;
            float y = line.yMax;
            ForEachChild(property, child =>
            {
                string heading = Heading(child.name);
                if (heading != null)
                {
                    y += HeadingSpace;
                    EditorGUI.LabelField(new Rect(position.x, y, position.width, line.height), heading, EditorStyles.boldLabel);
                    y += line.height;
                }
                y += EditorGUIUtility.standardVerticalSpacing;
                float height = EditorGUI.GetPropertyHeight(child, true);
                var area = new Rect(position.x, y, position.width, height);
                var text = new GUIContent(child.displayName, Attribute<DescriptionAttribute>(child.name)?.Description);
                if (IsShare(child.name)) EditorGUI.Slider(area, child, 0f, 1f, text);
                else EditorGUI.PropertyField(area, child, text, true);
                y += height;
            });
            EditorGUI.indentLevel--;
        }

        string Heading(string field) => Attribute<CategoryAttribute>(field)?.Category;

        T Attribute<T>(string field) where T : Attribute => Described.GetField(field)?.GetCustomAttribute<T>();

        static void ForEachChild(SerializedProperty property, Action<SerializedProperty> visit)
        {
            var child = property.Copy();
            var end = property.GetEndProperty();
            for (bool more = child.NextVisible(true); more && !SerializedProperty.EqualContents(child, end); more = child.NextVisible(false))
                visit(child);
        }
    }

    [CustomPropertyDrawer(typeof(SynthRecipe))]
    public sealed class SynthRecipeDrawer : DescribedDrawer
    {
        protected override Type Described => typeof(SynthRecipe);
    }

    [CustomPropertyDrawer(typeof(SynthLayer))]
    public sealed class SynthLayerDrawer : DescribedDrawer
    {
        protected override Type Described => typeof(SynthLayer);
        protected override bool IsShare(string field) => field == nameof(SynthLayer.Attack);
    }
}
