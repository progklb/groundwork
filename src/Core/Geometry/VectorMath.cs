using System.Numerics;

namespace Groundwork.Geometry
{
    static class VectorMath
    {
        /// <summary>The direction of a vector. One with no length stays zero, where Vector3.Normalize would give NaN.</summary>
        public static Vector3 Direction(this Vector3 v)
        {
            float length = v.Length();
            return length > 0f ? v / length : Vector3.Zero;
        }

        /// <inheritdoc cref="Direction(Vector3)"/>
        public static Vector2 Direction(this Vector2 v)
        {
            float length = v.Length();
            return length > 0f ? v / length : Vector2.Zero;
        }
    }
}
