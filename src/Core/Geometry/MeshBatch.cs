using System;
using System.Collections.Generic;
using System.Numerics;

namespace Groundwork.Geometry
{
    /// <summary>
    /// Collects coloured solids into one mesh, so that a whole forest can be a single draw call.
    /// Matrices are in System.Numerics order: scale * rotation * translation.
    /// </summary>
    public sealed class MeshBatch
    {
        static readonly Vector3[] BoxCorners =
        {
            new Vector3(-.5f, -.5f, -.5f), new Vector3(.5f, -.5f, -.5f), new Vector3(.5f, -.5f, .5f), new Vector3(-.5f, -.5f, .5f),
            new Vector3(-.5f, .5f, -.5f), new Vector3(.5f, .5f, -.5f), new Vector3(.5f, .5f, .5f), new Vector3(-.5f, .5f, .5f),
        };

        static readonly Face[] BoxFaces =
        {
            new Face(Vector3.UnitY, 4, 7, 6, 5), new Face(-Vector3.UnitY, 0, 1, 2, 3),
            new Face(-Vector3.UnitZ, 0, 4, 5, 1), new Face(Vector3.UnitZ, 2, 6, 7, 3),
            new Face(Vector3.UnitX, 1, 5, 6, 2), new Face(-Vector3.UnitX, 3, 7, 4, 0),
        };

        /// <summary>The middles of a unit cube's twelve edges.</summary>
        static readonly Vector3[] StoneCorners =
        {
            new Vector3(.5f, .5f, 0f), new Vector3(.5f, -.5f, 0f), new Vector3(-.5f, .5f, 0f), new Vector3(-.5f, -.5f, 0f),
            new Vector3(.5f, 0f, .5f), new Vector3(.5f, 0f, -.5f), new Vector3(-.5f, 0f, .5f), new Vector3(-.5f, 0f, -.5f),
            new Vector3(0f, .5f, .5f), new Vector3(0f, .5f, -.5f), new Vector3(0f, -.5f, .5f), new Vector3(0f, -.5f, -.5f),
        };

        static readonly Face[] StoneFaces = FindStoneFaces();

        readonly List<Vector3> _positions = new List<Vector3>();
        readonly List<Vector3> _normals = new List<Vector3>();
        readonly List<Rgba> _colors = new List<Rgba>();
        readonly List<int> _triangles = new List<int>();

        /// <summary>A unit cube centred on the origin, placed by the matrix.</summary>
        public MeshBatch AddBox(Matrix4x4 place, Rgba color) => AddFaces(BoxCorners, BoxFaces, place, color);

        /// <summary>
        /// A unit cube with its corners cut off, so it reads as a chiselled pebble and not a crate.
        /// Squash and tilt it with the matrix for variety.
        /// </summary>
        public MeshBatch AddStone(Matrix4x4 place, Rgba color) => AddFaces(StoneCorners, StoneFaces, place, color);

        /// <summary>A level square that faces up.</summary>
        public MeshBatch AddQuadUp(Vector3 center, float halfSize, Rgba color)
        {
            AddFan(Vector3.UnitY, color,
                center + new Vector3(-halfSize, 0f, -halfSize), center + new Vector3(-halfSize, 0f, halfSize),
                center + new Vector3(halfSize, 0f, halfSize), center + new Vector3(halfSize, 0f, -halfSize));
            return this;
        }

        /// <summary>A wall that hangs down from the edge between two points and faces along the normal.</summary>
        public MeshBatch AddWall(Vector3 a, Vector3 b, float drop, Vector3 normal, Rgba color)
        {
            Vector3 down = -Vector3.UnitY * drop;
            bool facesAway = Vector3.Dot(Vector3.Cross(b - a, -Vector3.UnitY), normal) < 0f;
            if (facesAway) AddFan(normal, color, a, a + down, b + down, b);
            else AddFan(normal, color, a, b, b + down, a + down);
            return this;
        }

        /// <summary>
        /// A solid turned around the Y axis, like a pot on a wheel. The profile gives the radius (X) and height (Y)
        /// from 0 to 1 along it, and should run from bottom to top so that the solid faces outward.
        /// </summary>
        public MeshBatch AddLathe(int rings, int sides, Func<float, Vector2> profile, Rgba color)
        {
            if (rings < 1) throw new ArgumentOutOfRangeException(nameof(rings), rings, "A lathe needs at least one ring.");
            if (sides < 3) throw new ArgumentOutOfRangeException(nameof(sides), sides, "A lathe needs at least three sides.");
            int start = _positions.Count;
            for (int r = 0; r <= rings; r++)
            {
                Vector2 p = profile(r / (float)rings);
                for (int s = 0; s <= sides; s++)
                {
                    float angle = s / (float)sides * MathF.PI * 2f;
                    float x = MathF.Cos(angle), z = MathF.Sin(angle);
                    Add(new Vector3(x * p.X, p.Y, z * p.X), new Vector3(x, 0.2f, z).Direction(), color);
                }
            }
            for (int r = 0; r < rings; r++)
            for (int s = 0; s < sides; s++)
            {
                int low = start + r * (sides + 1) + s, high = low + sides + 1;
                AddTriangle(low, high, low + 1);
                AddTriangle(low + 1, high, high + 1);
            }
            return this;
        }

        /// <summary>The mesh so far. The batch can go on growing afterwards.</summary>
        public MeshData Build() => new MeshData(_positions, _colors, _triangles, _normals);

        MeshBatch AddFaces(Vector3[] corners, Face[] faces, Matrix4x4 place, Rgba color)
        {
            // Normals need the inverse transpose, or squashing a solid would tilt them the wrong way.
            // A solid squashed completely flat has no inverse, and gets normals of zero.
            Matrix4x4 turn = Matrix4x4.Invert(place, out var inverse) ? Matrix4x4.Transpose(inverse) : default;
            foreach (var face in faces)
            {
                int start = _positions.Count;
                Vector3 normal = Vector3.TransformNormal(face.Normal, turn).Direction();
                foreach (int corner in face.Corners) Add(Vector3.Transform(corners[corner], place), normal, color);
                AddFanTriangles(start, face.Corners.Length);
            }
            return this;
        }

        void AddFan(Vector3 normal, Rgba color, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start = _positions.Count;
            Add(a, normal, color);
            Add(b, normal, color);
            Add(c, normal, color);
            Add(d, normal, color);
            AddFanTriangles(start, 4);
        }

        void AddFanTriangles(int start, int corners)
        {
            for (int i = 1; i < corners - 1; i++) AddTriangle(start, start + i, start + i + 1);
        }

        void AddTriangle(int a, int b, int c)
        {
            _triangles.Add(a);
            _triangles.Add(b);
            _triangles.Add(c);
        }

        void Add(Vector3 position, Vector3 normal, Rgba color)
        {
            _positions.Add(position);
            _normals.Add(normal);
            _colors.Add(color);
        }

        /// <summary>Six squares, one for each side of the cube, and eight triangles, one for each cut corner.</summary>
        static Face[] FindStoneFaces()
        {
            var normals = new List<Vector3> { Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ };
            for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
            for (int z = -1; z <= 1; z += 2)
                normals.Add(new Vector3(x, y, z).Direction());

            var faces = new List<Face>();
            foreach (var normal in normals)
            {
                // A face holds the corners that reach furthest along its normal.
                float furthest = float.MinValue;
                foreach (var p in StoneCorners) furthest = MathF.Max(furthest, Vector3.Dot(p, normal));
                var corners = new List<int>();
                Vector3 centre = Vector3.Zero;
                for (int i = 0; i < StoneCorners.Length; i++)
                {
                    if (Vector3.Dot(StoneCorners[i], normal) <= furthest - 1e-4f) continue;
                    corners.Add(i);
                    centre += StoneCorners[i];
                }
                centre /= corners.Count;

                // In order around the normal, so that every triangle of the fan faces outward.
                Vector3 across = (StoneCorners[corners[0]] - centre).Direction(), up = Vector3.Cross(normal, across);
                float Angle(int corner) => MathF.Atan2(Vector3.Dot(StoneCorners[corner] - centre, up), Vector3.Dot(StoneCorners[corner] - centre, across));
                corners.Sort((a, b) => Angle(a).CompareTo(Angle(b)));
                faces.Add(new Face(normal, corners.ToArray()));
            }
            return faces.ToArray();
        }

        /// <summary>One flat side of a solid: which way it faces, and its corners in the order that makes it do so.</summary>
        readonly struct Face
        {
            public readonly Vector3 Normal;
            public readonly int[] Corners;
            public Face(Vector3 normal, params int[] corners) { Normal = normal; Corners = corners; }
        }
    }
}
