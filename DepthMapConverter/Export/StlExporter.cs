
using System;
using System.Globalization;
using System.IO;
using DepthMapConverter.Models;

namespace DepthMapConverter.Export
{
    public class StlExporter
    {
        public void Export(Mesh mesh, string filePath)
        {
            if (mesh.Points.Count == 0 || mesh.Polygons.Count == 0)
                throw new InvalidOperationException(
                    "Модель не содержит геометрии."
                );

            using StreamWriter writer = new StreamWriter(filePath);

            writer.WriteLine("solid DepthMap");

            foreach (var polygon in mesh.Polygons)
            {
                var a = mesh.Points[polygon.A];
                var b = mesh.Points[polygon.B];
                var c = mesh.Points[polygon.C];

                Vector3D ab = new Vector3D(
                    b.X - a.X,
                    b.Y - a.Y,
                    b.Z - a.Z
                );

                Vector3D ac = new Vector3D(
                    c.X - a.X,
                    c.Y - a.Y,
                    c.Z - a.Z
                );

                Vector3D normal =
                    Vector3D.Cross(ab, ac).Normalize();

                writer.WriteLine(
                    $"  facet normal {F(normal.X)} {F(normal.Y)} {F(normal.Z)}"
                );

                writer.WriteLine("    outer loop");

                writer.WriteLine(
                    $"      vertex {F(a.X)} {F(a.Y)} {F(a.Z)}"
                );

                writer.WriteLine(
                    $"      vertex {F(b.X)} {F(b.Y)} {F(b.Z)}"
                );

                writer.WriteLine(
                    $"      vertex {F(c.X)} {F(c.Y)} {F(c.Z)}"
                );

                writer.WriteLine("    endloop");
                writer.WriteLine("  endfacet");
            }

            writer.WriteLine("endsolid DepthMap");
        }

        private string F(double value)
        {
            return value.ToString(
                "G17",
                CultureInfo.InvariantCulture
            );
        }
    }
}
