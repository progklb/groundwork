using System;
using System.Numerics;

namespace Groundwork.Geometry
{
    /// <summary>Makes closed 2D outlines to give to a <see cref="ShapeBatch"/>.</summary>
    public static class Outlines
    {
        /// <summary>An ellipse around the origin. With few segments it is a polygon.</summary>
        public static Vector2[] Ellipse(float radiusX, float radiusY, int segments = 16)
        {
            if (segments < 3) throw new ArgumentOutOfRangeException(nameof(segments), segments, "An ellipse needs at least three segments.");
            var points = new Vector2[segments];
            for (int i = 0; i < segments; i++)
            {
                float angle = i / (float)segments * MathF.PI * 2f;
                points[i] = new Vector2(MathF.Cos(angle) * radiusX, MathF.Sin(angle) * radiusY);
            }
            return points;
        }

        /// <summary>A strip along +X from the origin that narrows from one width to another. Widths are measured from its middle.</summary>
        public static Vector2[] Taper(float length, float baseWidth, float tipWidth, int segments = 10)
        {
            if (segments < 1) throw new ArgumentOutOfRangeException(nameof(segments), segments, "A taper needs at least one segment.");
            var points = new Vector2[(segments + 1) * 2];
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float width = baseWidth + (tipWidth - baseWidth) * t;
                points[i] = new Vector2(t * length, width);
                points[points.Length - 1 - i] = new Vector2(t * length, -width);
            }
            return points;
        }
    }
}
