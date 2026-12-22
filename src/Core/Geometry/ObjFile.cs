using System.Globalization;
using System.IO;
using System.Text;

namespace Groundwork.Geometry
{
    /// <summary>Writes meshes as .obj files, which most 3D tools can open. Not every tool shows the vertex colours.</summary>
    public static class ObjFile
    {
        /// <summary>Writes the mesh and leaves the stream open.</summary>
        public static void Write(Stream stream, MeshData mesh)
        {
            using var text = new StreamWriter(stream, new UTF8Encoding(false), 4096, leaveOpen: true) { NewLine = "\n" };
            for (int i = 0; i < mesh.Positions.Count; i++)
            {
                var p = mesh.Positions[i];
                var c = mesh.Colors[i];
                text.WriteLine($"v {Text(p.X)} {Text(p.Y)} {Text(p.Z)} {Text(c.R)} {Text(c.G)} {Text(c.B)}");
            }
            foreach (var n in mesh.Normals) text.WriteLine($"vn {Text(n.X)} {Text(n.Y)} {Text(n.Z)}");

            // The format counts from 1, and names a normal as position//normal.
            string Corner(int i) => mesh.Normals.Count > 0 ? $"{i + 1}//{i + 1}" : $"{i + 1}";
            for (int i = 0; i < mesh.Triangles.Count; i += 3)
                text.WriteLine($"f {Corner(mesh.Triangles[i])} {Corner(mesh.Triangles[i + 1])} {Corner(mesh.Triangles[i + 2])}");
        }

        static string Text(float value) => value.ToString("0.######", CultureInfo.InvariantCulture);
    }
}
