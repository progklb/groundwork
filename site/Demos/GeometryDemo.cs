using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using Groundwork.Foundation;
using Groundwork.Geometry;

namespace Groundwork.Site;

/// <summary>Builds small models for the page to draw.</summary>
public static partial class GeometryDemo
{
    private static MeshData _mesh = Solids.Box();

    /// <summary>Twelve numbers for each triangle: three corners, then a colour from 0 to 1.</summary>
    [JSExport]
    internal static double[] Build(int model, int sides, int seed)
    {
        _mesh = model switch { 0 => Gem(sides, seed), 1 => Cairn(sides, seed), _ => Tree(sides, seed) };
        var numbers = new List<double>();
        for (int i = 0; i < _mesh.Triangles.Count; i += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                var p = _mesh.Positions[_mesh.Triangles[i + k]];
                numbers.AddRange(new double[] { p.X, p.Y, p.Z });
            }
            var c = _mesh.Colors[_mesh.Triangles[i]];
            numbers.AddRange(new double[] { c.R, c.G, c.B });
        }
        return numbers.ToArray();
    }

    [JSExport]
    internal static string Obj()
    {
        using var file = new MemoryStream();
        ObjFile.Write(file, _mesh);
        return Encoding.UTF8.GetString(file.ToArray());
    }

    private static MeshData Gem(int sides, int seed)
    {
        var rng = new Rng(seed);
        float waist = rng.Range(0.7f, 1.15f), shoulder = rng.Range(0.35f, 0.8f), height = rng.Range(0.8f, 1.5f);
        var tint = new Rgba(rng.Range(0.4f, 0.95f), rng.Range(0.25f, 0.6f), rng.Range(0.6f, 1f));
        // The rings of the gem, from the bottom point to the flat top.
        var rings = new[] { new Vector2(0f, -1.3f), new Vector2(waist, 0f), new Vector2(shoulder, height * 0.6f), new Vector2(0f, height) };
        return new MeshBatch().AddLathe(3, sides, t => rings[(int)MathF.Round(t * 3f)], tint).Build();
    }

    private static MeshData Cairn(int stones, int seed)
    {
        var rng = new Rng(seed);
        var batch = new MeshBatch();
        float y = -1.3f;
        for (int i = 0; i < stones; i++)
        {
            float size = 1.9f * (1f - i / (stones + 1.5f)), tall = rng.Range(0.75f, 1.05f) * 3f / (stones + 1);
            float grey = rng.Range(0.5f, 0.8f);
            batch.AddStone(Matrix4x4.CreateScale(size, tall, size * rng.Range(0.75f, 1f)) * Matrix4x4.CreateRotationY(rng.Range(0f, 6f))
                * Matrix4x4.CreateTranslation(rng.Range(-0.08f, 0.08f), y + tall / 2f, rng.Range(-0.08f, 0.08f)), new Rgba(grey, grey * 0.97f, grey * 1.08f));
            y += tall * 0.9f;
        }
        return batch.Build();
    }

    private static MeshData Tree(int layers, int seed)
    {
        var rng = new Rng(seed);
        var batch = new MeshBatch().AddBox(Matrix4x4.CreateScale(0.3f, 1f, 0.3f) * Matrix4x4.CreateTranslation(0f, -0.9f, 0f), new Rgba(0.55f, 0.33f, 0.24f));
        for (int i = 0; i < layers; i++)
        {
            float t = i / (float)layers, size = (1.7f - t * 1.3f) * rng.Range(0.9f, 1.1f), tall = 2.1f / layers;
            batch.AddBox(Matrix4x4.CreateScale(size, tall, size) * Matrix4x4.CreateRotationY(rng.Range(-0.4f, 0.4f))
                * Matrix4x4.CreateTranslation(0f, -0.4f + tall * (i + 0.5f), 0f), new Rgba(0.2f + t * 0.25f, 0.5f + t * 0.3f, 0.32f + t * 0.1f));
        }
        return batch.Build();
    }
}
