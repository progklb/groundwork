using System;
using System.Collections.Generic;
using System.Numerics;

namespace Groundwork.Geometry
{
    /// <summary>
    /// Builds flat 2D shapes that look cut from stone: every triangle has its own tone, as though lit from the upper left.
    /// The tones are near white, so one mesh can be tinted for many things. Each part has a weight, which is stored
    /// in the X of its UVs for a shader to read, for example to decide how much the part sways.
    /// Shapes lie at Z = 0. One whose outline runs anticlockwise faces +Z.
    /// </summary>
    public sealed class ShapeBatch
    {
        static readonly Vector2 Light = new Vector2(-0.55f, 0.83f);

        readonly List<Vector3> _positions = new List<Vector3>();
        readonly List<Rgba> _colors = new List<Rgba>();
        readonly List<Vector2> _uvs = new List<Vector2>();
        readonly List<int> _triangles = new List<int>();

        /// <summary>
        /// Fills an outline with one triangle for each edge, meeting at the centre. Tones run from dark to light.
        /// The weight is that of the rim, and the centre's is 0.
        /// </summary>
        public ShapeBatch Facets(IReadOnlyList<Vector2> outline, Vector2 center, float dark = 0.66f, float light = 1f, float weight = 1f)
        {
            CheckOutline(outline);
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Count];
                float facing = Vector2.Dot(((a + b) * 0.5f - center).Direction(), Light) * 0.5f + 0.5f;
                float jitter = MathF.Sin(i * 12.9898f) * 43758.5453f % 1f * 0.05f;
                float tone = Clamp01(dark + (light - dark) * Clamp01(facing) + jitter);
                var color = new Rgba(tone, tone, tone);
                AddTriangle(Add(center, color, 0f), Add(a, color, weight), Add(b, color, weight));
            }
            return this;
        }

        /// <summary>Fills an outline with white that fades to nothing at the rim.</summary>
        public ShapeBatch Halo(IReadOnlyList<Vector2> outline, Vector2 center)
        {
            CheckOutline(outline);
            int middle = Add(center, Rgba.White, 0f);
            foreach (var point in outline) Add(point, new Rgba(1f, 1f, 1f, 0f), 0f);
            for (int i = 0; i < outline.Count; i++) AddTriangle(middle, middle + 1 + i, middle + 1 + (i + 1) % outline.Count);
            return this;
        }

        /// <summary>Draws a line around an outline, on the outside. A negative width puts it on the inside.</summary>
        public ShapeBatch Stroke(IReadOnlyList<Vector2> outline, float width, Rgba color, float weight = 1f)
        {
            CheckOutline(outline);
            int start = _positions.Count, count = outline.Count;
            float side = Area(outline) >= 0f ? width : -width;
            for (int i = 0; i < count; i++)
            {
                Vector2 along = (outline[(i + 1) % count] - outline[(i + count - 1) % count]).Direction();
                Add(outline[i], color, weight);
                Add(outline[i] + new Vector2(along.Y, -along.X) * side, color, weight);
            }
            for (int i = 0; i < count; i++)
            {
                int inner = start + i * 2, next = start + (i + 1) % count * 2;
                AddTriangle(inner, inner + 1, next);
                AddTriangle(next, inner + 1, next + 1);
            }
            return this;
        }

        /// <summary>The mesh so far. The batch can go on growing afterwards.</summary>
        public MeshData Build() => new MeshData(_positions, _colors, _triangles, uvs: _uvs);

        static void CheckOutline(IReadOnlyList<Vector2> outline)
        {
            if (outline.Count < 3) throw new ArgumentException($"An outline needs at least three points, but this has {outline.Count}.", nameof(outline));
        }

        /// <summary>Twice the area inside, and negative when the points run clockwise.</summary>
        static float Area(IReadOnlyList<Vector2> outline)
        {
            float area = 0f;
            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 a = outline[i], b = outline[(i + 1) % outline.Count];
                area += a.X * b.Y - b.X * a.Y;
            }
            return area;
        }

        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        void AddTriangle(int a, int b, int c)
        {
            _triangles.Add(a);
            _triangles.Add(b);
            _triangles.Add(c);
        }

        int Add(Vector2 point, Rgba color, float weight)
        {
            _positions.Add(new Vector3(point, 0f));
            _colors.Add(color);
            _uvs.Add(new Vector2(weight, 0f));
            return _positions.Count - 1;
        }
    }
}
