using System.Globalization;
using System.Numerics;
using System.Text;
using Groundwork.Geometry;
using Xunit;

namespace Groundwork.Tests;

public class MeshDataTests
{
    static readonly Vector3[] Corners = { Vector3.Zero, Vector3.UnitX, Vector3.UnitY };
    static readonly Rgba[] Colors = { Rgba.White, Rgba.White, new(0.25f, 0.5f, 1f) };

    [Fact]
    public void ABrokenMesh_IsRejected()
    {
        Assert.Throws<ArgumentException>(() => new MeshData(Corners, Colors, new[] { 0, 1 }));
        Assert.Throws<ArgumentException>(() => new MeshData(Corners, Colors, new[] { 0, 1, 3 }));
        Assert.Throws<ArgumentException>(() => new MeshData(Corners, Colors.Take(2), new[] { 0, 1, 2 }));
        Assert.Throws<ArgumentException>(() => new MeshData(Corners, Colors, new[] { 0, 1, 2 }, normals: new[] { Vector3.UnitZ }));
    }

    [Fact]
    public void AnObjFile_ReadsTheSameInEveryLanguage()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE"); // which writes 0,5
            using var stream = new MemoryStream();
            ObjFile.Write(stream, new MeshData(Corners, Colors, new[] { 0, 1, 2 }, normals: Enumerable.Repeat(Vector3.UnitZ, 3)));
            Assert.Equal("v 0 0 0 1 1 1\nv 1 0 0 1 1 1\nv 0 1 0 0.25 0.5 1\nvn 0 0 1\nvn 0 0 1\nvn 0 0 1\nf 1//1 2//2 3//3\n", Encoding.UTF8.GetString(stream.ToArray()));
        }
        finally { CultureInfo.CurrentCulture = before; }
    }
}
