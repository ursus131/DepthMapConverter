
using System.Globalization;
using System.IO;
using DepthMapConverter.Models;

namespace DepthMapConverter.Export
{
    public class ObjExporter
    {
        public void Export(Mesh mesh, string filePath)
        {
            using StreamWriter writer = new StreamWriter(filePath);

            writer.WriteLine("# DepthMapConverter OBJ");

            // Вершины
            foreach (var point in mesh.Points)
            {
                writer.WriteLine(
                    $"v {F(point.X)} {F(point.Y)} {F(point.Z)}"
                );
            }

            // Треугольники
            foreach (var polygon in mesh.Polygons)
            {
                writer.WriteLine(
                    $"f {polygon.A + 1} {polygon.B + 1} {polygon.C + 1}"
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
