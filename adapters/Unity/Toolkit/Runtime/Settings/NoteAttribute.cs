using System;
using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Shows a note above a field in the Inspector, for things that a tooltip would hide.</summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public sealed class NoteAttribute : PropertyAttribute
    {
        public string Text { get; }
        public bool IsWarning { get; }

        public NoteAttribute(string text, bool isWarning = false)
        {
            Text = text;
            IsWarning = isWarning;
        }
    }
}
