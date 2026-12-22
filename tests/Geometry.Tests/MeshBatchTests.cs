using System.Numerics;
using Groundwork.Geometry;
using Xunit;

namespace Groundwork.Tests;

public class MeshBatchTests
{
    static readonly Rgba Grey = new(0.5f, 0.5f, 0.5f);

    /// <summary>Tilted, stretched and moved away from the origin.</summary>
    static readonly Vector3 Centre = new(3f, -2f, 5f);
    static readonly Matrix4x4 Awkward = Matrix4x4.CreateScale(2f, 0.6f, 1.3f) * Matrix4x4.CreateFromYawPitchRoll(0.5f, 0.2f, -0.1f) * Matrix4x4.CreateTranslation(Centre);

    static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, Vector3 Normal)> Triangles(MeshData mesh)
    {
        for (int i = 0; i < mesh.Triangles.Count; i += 3)
            yield return (mesh.Positions[mesh.Triangles[i]], mesh.Positions[mesh.Triangles[i + 1]], mesh.Positions[mesh.Triangles[i + 2]], mesh.Normals[mesh.Triangles[i]]);
    }

    static Vector3 Facing((Vector3 A, Vector3 B, Vector3 C, Vector3 Normal) t) => Vector3.Cross(t.B - t.A, t.C - t.A);

    /// <summary>The volume inside a closed mesh. It comes out wrong if there is a hole or any triangle is inside out.</summary>
    static float Volume(MeshData mesh) => Triangles(mesh).Sum(t => Vector3.Dot(t.A, Vector3.Cross(t.B, t.C))) / 6f;

    [Theory]
    [InlineData(true, 12, 2f * 0.6f * 1.3f)]
    [InlineData(false, 20, 2f * 0.6f * 1.3f * 5f / 6f)] // cutting its corners off takes a sixth of a cube
    public void ASolid_IsClosed_AndFacesOutward(bool box, int triangles, float volume)
    {
        var batch = new MeshBatch();
        var mesh = (box ? batch.AddBox(Awkward, Grey) : batch.AddStone(Awkward, Grey)).Build();

        Assert.Equal(triangles, mesh.Triangles.Count / 3);
        Assert.Equal(volume, Volume(mesh), 0.001f);
        Assert.All(Triangles(mesh), t =>
        {
            Assert.True(Vector3.Dot(Facing(t), (t.A + t.B + t.C) / 3f - Centre) > 0f);
            Assert.Equal(1f, Vector3.Dot(Vector3.Normalize(Facing(t)), t.Normal), 0.001f);
        });
    }

    [Fact]
    public void ASolidSquashedFlat_HasNoNaNs()
    {
        var mesh = new MeshBatch().AddStone(Matrix4x4.CreateScale(1f, 0f, 1f), Grey).Build();
        Assert.All(mesh.Normals, n => Assert.False(float.IsNaN(n.X + n.Y + n.Z)));
    }

    [Fact]
    public void AQuad_FacesUp()
    {
        var mesh = new MeshBatch().AddQuadUp(new Vector3(1f, 2f, 3f), 0.5f, Grey).Build();
        Assert.All(Triangles(mesh), t => Assert.Equal(Vector3.UnitY, Vector3.Normalize(Facing(t))));
        Assert.Equal(1f, Triangles(mesh).Sum(t => Facing(t).Length() / 2f), 0.001f);
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(-1f)]
    public void AWall_FacesTheWayItIsTold_AndHangsDown(float direction)
    {
        var normal = new Vector3(0f, 0f, direction);
        var mesh = new MeshBatch().AddWall(new Vector3(0f, 5f, 0f), new Vector3(2f, 5f, 0f), 3f, normal, Grey).Build();
        Assert.All(Triangles(mesh), t => Assert.Equal(normal, Vector3.Normalize(Facing(t))));
        Assert.Equal(6f, Triangles(mesh).Sum(t => Facing(t).Length() / 2f), 0.001f);
        Assert.Equal(2f, mesh.Positions.Min(p => p.Y));
    }

    [Fact]
    public void TheSolids_AreTheSizeTheySay_AndFaceOutward()
    {
        Assert.InRange(Volume(Solids.Ball()), 2.5f, 4f / 3f * MathF.PI);
        Assert.Equal(1f, Volume(Solids.Box()), 0.001f);
        Assert.True(Volume(Solids.Limb()) > 0f);
        Assert.True(Volume(Solids.Cone()) > 0f);
        foreach (var solid in new[] { Solids.Cone(), Solids.Limb() })
        {
            Assert.Equal(0f, solid.Positions.Min(p => p.Y));
            Assert.Equal(1f, solid.Positions.Max(p => p.Y));
        }
    }

    [Fact]
    public void ABatch_KeepsEveryPart_AndCanGrowAfterBuilding()
    {
        var red = new Rgba(1f, 0f, 0f);
        var batch = new MeshBatch().AddBox(Matrix4x4.Identity, Grey);
        var first = batch.Build();
        var both = batch.AddLathe(2, 5, t => new Vector2(1f, t), red).Build();

        Assert.Equal(24, first.Positions.Count);
        Assert.Equal(first.Positions, both.Positions.Take(24));
        Assert.All(both.Colors.Skip(24), c => Assert.Equal(red, c));
        Assert.All(both.Triangles.Skip(36), i => Assert.True(i >= 24));
    }
}
