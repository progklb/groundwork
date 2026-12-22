using System.Numerics;
using Groundwork.Geometry;

// Writes a small scene as an .obj file, without a game engine: dotnet run --project samples/GeometryDemo [folder]
var folder = args.Length > 0 ? args[0] : "models";
Directory.CreateDirectory(folder);

var random = new Random(11);
float Range(float a, float b) => a + (b - a) * (float)random.NextDouble();
Matrix4x4 Place(Vector3 size, float turn, Vector3 at) =>
    Matrix4x4.CreateScale(size) * Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(at);

var scene = new MeshBatch().AddQuadUp(Vector3.Zero, 12f, new Rgba(0.62f, 0.68f, 0.5f));

// A cairn of seven stones, each smaller than the one below.
for (int i = 0; i < 7; i++)
{
    float size = 3f - i * 0.35f;
    scene.AddStone(Place(new Vector3(size, 0.9f, size * 0.85f), Range(0f, 6f), new Vector3(Range(-0.2f, 0.2f), 0.45f + i * 0.8f, 0f)),
        new Rgba(0.5f + i * 0.05f, 0.5f + i * 0.05f, 0.52f + i * 0.05f));
}

// A ring of trees around it.
for (int i = 0; i < 14; i++)
{
    float angle = i / 14f * MathF.PI * 2f, size = Range(0.8f, 1.4f);
    var at = new Vector3(MathF.Cos(angle), 0f, MathF.Sin(angle)) * Range(7f, 10f);
    scene.AddBox(Place(new Vector3(0.35f, 2f, 0.35f) * size, 0f, at + Vector3.UnitY * size), new Rgba(0.6f, 0.36f, 0.26f));
    scene.AddBox(Place(new Vector3(1.9f, 1.1f, 1.9f) * size, angle, at + Vector3.UnitY * 2.4f * size), new Rgba(0.27f, 0.43f, 0.32f));
    scene.AddBox(Place(new Vector3(1.2f, 0.9f, 1.2f) * size, angle, at + Vector3.UnitY * 3.3f * size), new Rgba(0.36f, 0.52f, 0.38f));
}

var path = Path.Combine(folder, "cairn.obj");
using var file = File.Create(path);
ObjFile.Write(file, scene.Build());
Console.WriteLine(path);
