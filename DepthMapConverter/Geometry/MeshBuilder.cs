
using System;
using DepthMapConverter.Models;
using Point3D = DepthMapConverter.Models.Point;

namespace DepthMapConverter.Geometry
{
    public class MeshBuilder
    {
        public Mesh Build(double[,] depthMap)
        {
            int height = depthMap.GetLength(0);
            int width = depthMap.GetLength(1);

            Mesh mesh = new Mesh();

            int[,] pointIndex = new int[height, width];

            // Масштаб глубины
            const double depthScale = 0.1;

            // Максимальная разница глубины
            // между соседними вершинами
            const double maxDepthDifference = 5.0;

            // Создание вершин
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pointIndex[y, x] = -1;

                    double depth = depthMap[y, x];

                    if (depth == 0.0)
                        continue;

                    pointIndex[y, x] = mesh.Points.Count;

                    mesh.Points.Add(
                        new Point3D(
                            x,
                            height - 1 - y,
                            -depth * depthScale
                        )
                    );
                }
            }

            // Построение треугольников
            for (int y = 0; y < height - 1; y++)
            {
                for (int x = 0; x < width - 1; x++)
                {
                    int topLeft = pointIndex[y, x];
                    int topRight = pointIndex[y, x + 1];

                    int bottomLeft = pointIndex[y + 1, x];
                    int bottomRight = pointIndex[y + 1, x + 1];

                    // Проверяем наличие всех четырех вершин
                    if (topLeft < 0 ||
                        topRight < 0 ||
                        bottomLeft < 0 ||
                        bottomRight < 0)
                    {
                        continue;
                    }

                    double z1 = mesh.Points[topLeft].Z;
                    double z2 = mesh.Points[topRight].Z;
                    double z3 = mesh.Points[bottomLeft].Z;
                    double z4 = mesh.Points[bottomRight].Z;

                    // Проверяем перепад глубины
                    double minZ = Math.Min(
                        Math.Min(z1, z2),
                        Math.Min(z3, z4)
                    );

                    double maxZ = Math.Max(
                        Math.Max(z1, z2),
                        Math.Max(z3, z4)
                    );

                    if (maxZ - minZ > maxDepthDifference)
                        continue;

                    // Первый треугольник
                    mesh.Polygons.Add(
                        new Polygon(
                            topLeft,
                            bottomLeft,
                            topRight
                        )
                    );

                    // Второй треугольник
                    mesh.Polygons.Add(
                        new Polygon(
                            topRight,
                            bottomLeft,
                            bottomRight
                        )
                    );
                }
            }

            return mesh;
        }
    }
}
