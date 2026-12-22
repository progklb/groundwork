using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Groundwork.Geometry
{
    /// <summary>
    /// A finished mesh as plain numbers, for an engine adapter or a file writer to turn into something visible.
    /// Y is up. A triangle's front is the side that (b - a) × (c - a) points to.
    /// </summary>
    public sealed class MeshData
    {
        public IReadOnlyList<Vector3> Positions { get; }
        public IReadOnlyList<Rgba> Colors { get; }
        /// <summary>One for each position, or none for a mesh that is not lit.</summary>
        public IReadOnlyList<Vector3> Normals { get; }
        /// <summary>One for each position, or none.</summary>
        public IReadOnlyList<Vector2> Uvs { get; }
        /// <summary>Three positions for each triangle, by index.</summary>
        public IReadOnlyList<int> Triangles { get; }

        /// <summary>Copies the lists, so later changes to them do not reach the mesh.</summary>
        public MeshData(IEnumerable<Vector3> positions, IEnumerable<Rgba> colors, IEnumerable<int> triangles,
            IEnumerable<Vector3>? normals = null, IEnumerable<Vector2>? uvs = null)
        {
            var points = positions.ToArray();
            Positions = points;
            Colors = OnePerPosition(colors, points.Length, nameof(colors));
            Normals = normals == null ? Array.Empty<Vector3>() : OnePerPosition(normals, points.Length, nameof(normals));
            Uvs = uvs == null ? Array.Empty<Vector2>() : OnePerPosition(uvs, points.Length, nameof(uvs));

            var corners = triangles.ToArray();
            if (corners.Length % 3 != 0) throw new ArgumentException($"Triangles need three corners each, but there are {corners.Length}.", nameof(triangles));
            foreach (int corner in corners)
                if (corner < 0 || corner >= points.Length)
                    throw new ArgumentException($"A triangle uses position {corner}, but there are {points.Length}.", nameof(triangles));
            Triangles = corners;
        }

        static T[] OnePerPosition<T>(IEnumerable<T> values, int positions, string name)
        {
            var list = values.ToArray();
            if (list.Length != positions) throw new ArgumentException($"There are {positions} positions but {list.Length} {name}.", name);
            return list;
        }
    }
}
