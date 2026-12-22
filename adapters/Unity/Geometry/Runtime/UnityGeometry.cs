using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Numerics = System.Numerics;

namespace Groundwork.Geometry.Unity
{
    /// <summary>
    /// Turns finished meshes into Unity's, and lets the batches take Unity's vectors, matrices and colours directly.
    /// </summary>
    public static class UnityGeometry
    {
        const int MostVerticesFor16Bits = 65535;

        /// <summary>
        /// Makes a Unity mesh. Its colours are converted to linear, which is what shaders expect in a project that uses linear
        /// colour. Give some slack to a mesh whose shader moves its vertices, so it isn't culled while part of it is in view.
        /// </summary>
        public static Mesh ToMesh(this MeshData data, string name, float boundsSlack = 0f)
        {
            int count = data.Positions.Count;
            var vertices = new Vector3[count];
            var colors = new Color[count];
            for (int i = 0; i < count; i++)
            {
                vertices[i] = data.Positions[i].ToUnity();
                colors[i] = data.Colors[i].ToUnity().linear;
            }

            var mesh = new Mesh { name = name, indexFormat = count > MostVerticesFor16Bits ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            if (data.Normals.Count > 0)
            {
                var normals = new Vector3[count];
                for (int i = 0; i < count; i++) normals[i] = data.Normals[i].ToUnity();
                mesh.SetNormals(normals);
            }
            if (data.Uvs.Count > 0) mesh.SetUVs(0, data.Uvs.ToUnity());
            mesh.SetTriangles(data.Triangles.ToArray(), 0);
            mesh.RecalculateBounds();
            if (boundsSlack > 0f)
            {
                var bounds = mesh.bounds;
                bounds.Expand(boundsSlack);
                mesh.bounds = bounds;
            }
            return mesh;
        }

        public static MeshBatch AddBox(this MeshBatch batch, Matrix4x4 place, Color color) => batch.AddBox(place.ToNumerics(), color.ToRgba());

        public static MeshBatch AddStone(this MeshBatch batch, Matrix4x4 place, Color color) => batch.AddStone(place.ToNumerics(), color.ToRgba());

        public static MeshBatch AddQuadUp(this MeshBatch batch, Vector3 center, float halfSize, Color color) =>
            batch.AddQuadUp(center.ToNumerics(), halfSize, color.ToRgba());

        public static MeshBatch AddWall(this MeshBatch batch, Vector3 a, Vector3 b, float drop, Vector3 normal, Color color) =>
            batch.AddWall(a.ToNumerics(), b.ToNumerics(), drop, normal.ToNumerics(), color.ToRgba());

        public static ShapeBatch Facets(this ShapeBatch batch, IReadOnlyList<Vector2> outline, Vector2 center, float dark = 0.66f, float light = 1f, float weight = 1f) =>
            batch.Facets(outline.ToNumerics(), center.ToNumerics(), dark, light, weight);

        public static ShapeBatch Halo(this ShapeBatch batch, IReadOnlyList<Vector2> outline, Vector2 center) =>
            batch.Halo(outline.ToNumerics(), center.ToNumerics());

        public static ShapeBatch Stroke(this ShapeBatch batch, IReadOnlyList<Vector2> outline, float width, Color color, float weight = 1f) =>
            batch.Stroke(outline.ToNumerics(), width, color.ToRgba(), weight);

        public static Vector2[] ToUnity(this IReadOnlyList<Numerics.Vector2> points)
        {
            var result = new Vector2[points.Count];
            for (int i = 0; i < result.Length; i++) result[i] = new Vector2(points[i].X, points[i].Y);
            return result;
        }

        static Numerics.Vector2[] ToNumerics(this IReadOnlyList<Vector2> points)
        {
            var result = new Numerics.Vector2[points.Count];
            for (int i = 0; i < result.Length; i++) result[i] = points[i].ToNumerics();
            return result;
        }

        static Vector3 ToUnity(this Numerics.Vector3 v) => new Vector3(v.X, v.Y, v.Z);
        static Color ToUnity(this Rgba c) => new Color(c.R, c.G, c.B, c.A);
        static Numerics.Vector2 ToNumerics(this Vector2 v) => new Numerics.Vector2(v.x, v.y);
        static Numerics.Vector3 ToNumerics(this Vector3 v) => new Numerics.Vector3(v.x, v.y, v.z);
        static Rgba ToRgba(this Color c) => new Rgba(c.r, c.g, c.b, c.a);

        /// <summary>Unity multiplies a matrix by a column, and System.Numerics a row by a matrix, so rows and columns swap.</summary>
        static Numerics.Matrix4x4 ToNumerics(this Matrix4x4 m) => new Numerics.Matrix4x4(
            m.m00, m.m10, m.m20, m.m30,
            m.m01, m.m11, m.m21, m.m31,
            m.m02, m.m12, m.m22, m.m32,
            m.m03, m.m13, m.m23, m.m33);
    }
}
