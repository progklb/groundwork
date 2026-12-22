using System.Numerics;
using Groundwork.Geometry;
using Xunit;

namespace Groundwork.Tests;

public class ShapeBatchTests
{
    static readonly Vector2[] Square = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };

    static float Area(MeshData mesh) => Enumerable.Range(0, mesh.Triangles.Count / 3).Sum(i =>
    {
        Vector3 a = mesh.Positions[mesh.Triangles[i * 3]], b = mesh.Positions[mesh.Triangles[i * 3 + 1]], c = mesh.Positions[mesh.Triangles[i * 3 + 2]];
        return Vector3.Cross(b - a, c - a).Z / 2f;
    });

    [Fact]
    public void Facets_FillTheOutline_AndAreLitFromTheUpperLeft()
    {
        var mesh = new ShapeBatch().Facets(Square, Vector2.Zero, 0.4f, 0.9f, 0.7f).Build();
        float Tone(int side) => mesh.Colors[mesh.Triangles[side * 3]].R;

        Assert.Equal(4f, Area(mesh), 0.001f);
        Assert.All(mesh.Colors, c => Assert.InRange(c.R, 0.35f, 0.95f));
        Assert.True(Tone(2) > Tone(0), "the top is lighter than the bottom");
        Assert.True(Tone(3) > Tone(1), "the left is lighter than the right");
        Assert.Equal(new[] { 0f, 0.7f, 0.7f }, mesh.Uvs.Take(3).Select(uv => uv.X));
    }

    [Theory]
    [InlineData(false, 0.1f, 1.1f)]
    [InlineData(true, 0.1f, 1.1f)]
    [InlineData(false, -0.1f, 0.9f)]
    public void AStroke_GoesOutside_WhicheverWayTheOutlineRuns(bool clockwise, float width, float edge)
    {
        var circle = Outlines.Ellipse(1f, 1f, 24);
        if (clockwise) Array.Reverse(circle);
        var mesh = new ShapeBatch().Stroke(circle, width, Rgba.White).Build();
        Assert.All(mesh.Positions.Where((_, i) => i % 2 == 1), p => Assert.Equal(edge, p.Length(), 0.001f));
    }

    [Fact]
    public void AHalo_FadesToNothingAtTheRim()
    {
        var mesh = new ShapeBatch().Halo(Square, Vector2.Zero).Build();
        Assert.Equal(new[] { 1f, 0f, 0f, 0f, 0f }, mesh.Colors.Select(c => c.A));
        Assert.Equal(4f, Area(mesh), 0.001f);
    }

    [Fact]
    public void ATaper_NarrowsFromItsBaseToItsTip()
    {
        var taper = Outlines.Taper(2f, 0.5f, 0.1f, 4);
        Assert.Equal(10, taper.Length);
        Assert.Equal(1f, taper.Where(p => p.X == 0f).Max(p => p.Y) - taper.Where(p => p.X == 0f).Min(p => p.Y), 0.001f);
        Assert.Equal(0.2f, taper.Where(p => p.X == 2f).Max(p => p.Y) - taper.Where(p => p.X == 2f).Min(p => p.Y), 0.001f);
    }

    [Fact]
    public void AnOutlineWithTooFewPoints_IsRejected() =>
        Assert.Throws<ArgumentException>(() => new ShapeBatch().Facets(new[] { Vector2.Zero, Vector2.One }, Vector2.Zero));
}
