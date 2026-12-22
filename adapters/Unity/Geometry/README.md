# Geometry for Unity

```csharp
using Groundwork.Geometry;
using Groundwork.Geometry.Unity;

var rocks = new MeshBatch();
rocks.AddStone(Matrix4x4.TRS(Vector3.up, Quaternion.Euler(0f, 30f, 8f), new Vector3(2f, 0.8f, 1.7f)), Color.gray);
GetComponent<MeshFilter>().sharedMesh = rocks.Build().ToMesh("Rocks");
```

The batches take Unity's vectors, matrices and colours. `ToMesh` makes a new `Mesh` every time, so keep the ones you share, and
destroy the ones you no longer need. Colours arrive in the shader as linear vertex colours.
