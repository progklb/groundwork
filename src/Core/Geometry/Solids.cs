using System;
using System.Numerics;

namespace Groundwork.Geometry
{
    /// <summary>White low-poly solids to scale, tint and combine into creatures and props.</summary>
    public static class Solids
    {
        /// <summary>A coarse sphere of radius 1.</summary>
        public static MeshData Ball() => Lathe(5, 7, t => new Vector2(MathF.Sin(t * MathF.PI), -MathF.Cos(t * MathF.PI)));

        /// <summary>A cone of radius 0.5 with its base at the origin and its tip 1 above it. The base is open.</summary>
        public static MeshData Cone() => Lathe(3, 6, t => new Vector2(0.5f * (1f - t), t));

        /// <summary>A limb from the origin to 1 above it, thicker at the root.</summary>
        public static MeshData Limb() => Lathe(4, 6, t => new Vector2(t <= 0f || t >= 1f ? 0.02f : 0.5f + (0.32f - 0.5f) * t, t));

        /// <summary>A unit cube centred on the origin.</summary>
        public static MeshData Box() => new MeshBatch().AddBox(Matrix4x4.Identity, Rgba.White).Build();

        static MeshData Lathe(int rings, int sides, Func<float, Vector2> profile) => new MeshBatch().AddLathe(rings, sides, profile, Rgba.White).Build();
    }
}
