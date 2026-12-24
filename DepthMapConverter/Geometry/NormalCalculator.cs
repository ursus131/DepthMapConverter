
using System.Collections.Generic;
using DepthMapConverter.Models;
using MeshPoint = DepthMapConverter.Models.Point;

namespace DepthMapConverter.Geometry
{
    public class NormalCalculator
    {
        // Расчёт нормали одного треугольника
        public Vector3D CalculateFaceNormal(Mesh mesh, Polygon polygon)
        {
            MeshPoint a = mesh.Points[polygon.A];
            MeshPoint b = mesh.Points[polygon.B];
            MeshPoint c = mesh.Points[polygon.C];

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

            return Vector3D.Cross(ab, ac).Normalize();
        }

        // Расчёт нормалей всех треугольников
        public List<Vector3D> CalculateFaceNormals(Mesh mesh)
        {
            List<Vector3D> normals = new List<Vector3D>();

            foreach (Polygon polygon in mesh.Polygons)
            {
                normals.Add(CalculateFaceNormal(mesh, polygon));
            }

            return normals;
        }

        // Расчёт усреднённых нормалей вершин
        public List<Vector3D> CalculateVertexNormals(Mesh mesh)
        {
            List<Vector3D> vertexNormals = new List<Vector3D>();

            for (int i = 0; i < mesh.Points.Count; i++)
            {
                vertexNormals.Add(new Vector3D(0, 0, 0));
            }

            foreach (Polygon polygon in mesh.Polygons)
            {
                Vector3D normal = CalculateFaceNormal(mesh, polygon);

                vertexNormals[polygon.A] =
                    vertexNormals[polygon.A] + normal;

                vertexNormals[polygon.B] =
                    vertexNormals[polygon.B] + normal;

                vertexNormals[polygon.C] =
                    vertexNormals[polygon.C] + normal;
            }

            for (int i = 0; i < vertexNormals.Count; i++)
            {
                vertexNormals[i] = vertexNormals[i].Normalize();
            }

            return vertexNormals;
        }
    }
}
