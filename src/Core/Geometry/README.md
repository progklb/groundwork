# Geometry

Builds low-poly meshes in code, so a game needs no 3D files. The result is plain numbers that any engine can use.

```csharp
MeshData cairn = new MeshBatch()
    .AddStone(Matrix4x4.CreateScale(2f, 0.8f, 1.7f), new Rgba(0.5f, 0.5f, 0.55f))
    .AddStone(Matrix4x4.CreateScale(1.2f, 0.6f, 1f) * Matrix4x4.CreateTranslation(0f, 0.6f, 0f), new Rgba(0.7f, 0.7f, 0.7f))
    .Build();

using var file = File.Create("cairn.obj");
ObjFile.Write(file, cairn);
```

- **`MeshBatch`** collects boxes, stones, level squares, walls and turned solids into one mesh.
- **`Solids`** has a ball, cone, limb and box to scale and tint.
- **`ShapeBatch`** fills and outlines flat 2D shapes, with a different tone on every facet. `Outlines` makes the outlines.

Y is up. A triangle's front is the side that `(b - a) × (c - a)` points to. An adapter for an engine that draws the other
side has to flip the triangles.

In Unity, use [Geometry for Unity](../../../adapters/Unity/Geometry) to get a `Mesh`.
