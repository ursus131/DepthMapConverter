
using System.Globalization;
using System.IO;
using DepthMapConverter.Models;

namespace DepthMapConverter.Export
{
    public class PlyExporter
    {
        public void Export(Mesh mesh, string filePath)
        {
            using StreamWriter writer = new StreamWriter(filePath);

            // Заголовок PLY
            writer.WriteLine("ply");
            writer.WriteLine("format ascii 1.0");
            writer.WriteLine("comment DepthMapConverter");

            writer.WriteLine(
                $"element vertex {mesh.Points.Count}"
            );

            writer.WriteLine("property double x");
            writer.WriteLine("property double y");
            writer.WriteLine("property double z");

            writer.WriteLine(
                $"element face {mesh.Polygons.Count}"
            );

            writer.WriteLine("property list uchar int vertex_indices");
            writer.WriteLine("end_header");

            // Вершины
            foreach (var point in mesh.Points)
            {
                writer.WriteLine(
                    $"{F(point.X)} {F(point.Y)} {F(point.Z)}"
                );
            }

            // Грани
            foreach (var polygon in mesh.Polygons)
            {
                writer.WriteLine(
                    $"3 {polygon.A} {polygon.B} {polygon.C}"
                );
            }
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
