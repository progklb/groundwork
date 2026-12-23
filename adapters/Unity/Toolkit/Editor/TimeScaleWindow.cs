using UnityEditor;
using UnityEngine;

namespace Groundwork.Toolkit.Unity.Editor
{
    /// <summary>Slows the game down, speeds it up or pauses it while you test.</summary>
    internal sealed class TimeScaleWindow : EditorWindow
    {
        [MenuItem("Tools/Groundwork/Time Scale")]
        private static void Open() => GetWindow<TimeScaleWindow>("Time Scale");

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            float scale = EditorGUILayout.Slider("Time scale", Time.timeScale, 0f, 10f);
            if (EditorGUI.EndChangeCheck()) Time.timeScale = scale;

            EditorGUILayout.BeginHorizontal();
            foreach (float preset in new[] { 0f, 0.25f, 1f, 4f })
                if (GUILayout.Button(preset == 0f ? "Pause" : preset + "x")) Time.timeScale = preset;
            EditorGUILayout.EndHorizontal();
        }

        private void OnInspectorUpdate() => Repaint(); // the game can change it too
    }
}
