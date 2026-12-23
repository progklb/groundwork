using System.Runtime.InteropServices.JavaScript;
using Groundwork.Foundation;

namespace Groundwork.Site;

/// <summary>Grows an island from a seed.</summary>
public static partial class FoundationDemo
{
    private static readonly string[] Starts = { "Bram", "Oak", "Mist", "Fern", "Gull", "Star", "Moss", "Thorn", "Ember", "Salt" };
    private static readonly string[] Ends = { "holm", "reach", "ness", "wick", "moor", "haven", "fall", "skerry" };

    /// <summary>The height of every tile, row by row, where anything below 0 is sea.</summary>
    [JSExport]
    internal static double[] Heights(int seed, int width, int height)
    {
        var noise = new ValueNoise(seed);
        var heights = new double[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float dx = x / (float)(width - 1) * 2f - 1f, dy = y / (float)(height - 1) * 2f - 1f;
                float shore = MathUtil.SmoothStep(MathF.Sqrt(dx * dx + dy * dy));
                heights[y * width + x] = noise.Fractal(x * 0.13f, y * 0.13f, 5) - 0.12f - shore * 0.62f;
            }
        return heights;
    }

    [JSExport]
    internal static string Name(int seed)
    {
        var rng = new Rng(seed);
        return rng.Pick(Starts) + rng.Pick(Ends);
    }
}
