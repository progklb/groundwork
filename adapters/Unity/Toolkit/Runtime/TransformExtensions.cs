using UnityEngine;

namespace Groundwork.Toolkit.Unity
{
    /// <summary>Small additions to Unity's Transform.</summary>
    public static class TransformExtensions
    {
        /// <summary>Destroys everything under this object. In play mode they are gone at the end of the frame.</summary>
        public static void DestroyChildren(this Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i).gameObject;
                if (Application.isPlaying) Object.Destroy(child); else Object.DestroyImmediate(child);
            }
        }
    }
}
