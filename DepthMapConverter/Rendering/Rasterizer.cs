
using System;
using System.Drawing;
using DepthMapConverter.Models;
using DepthMapConverter.Geometry;

namespace DepthMapConverter.Rendering
{
    public class Rasterizer
    {
        private readonly NormalCalculator normalCalculator =
            new NormalCalculator();

        public Bitmap Render(
            Mesh mesh,
            int width,
            int height,
            ReflectionModel reflectionModel,
            Vector3D lightPosition,
            Vector3D cameraPosition)
        {
            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
            }

            if (mesh.Points.Count == 0 || mesh.Polygons.Count == 0)
                return bitmap;

            // Определяем границы модели
            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            foreach (var point in mesh.Points)
            {
                minX = Math.Min(minX, point.X);
                maxX = Math.Max(maxX, point.X);
                minY = Math.Min(minY, point.Y);
                maxY = Math.Max(maxY, point.Y);
            }

            double rangeX = Math.Max(maxX - minX, 1e-10);
            double rangeY = Math.Max(maxY - minY, 1e-10);

            // Масштабирование модели
            double scale = Math.Min(
                (width - 40.0) / rangeX,
                (height - 40.0) / rangeY
            );

            double offsetX = (width - rangeX * scale) / 2.0;
            double offsetY = (height - rangeY * scale) / 2.0;

            // Проекция 3D-вершин на экран
            double[,] screen = new double[mesh.Points.Count, 2];

            for (int i = 0; i < mesh.Points.Count; i++)
            {
                var point = mesh.Points[i];

                screen[i, 0] =
                    offsetX + (point.X - minX) * scale;

                screen[i, 1] =
                    height - offsetY - (point.Y - minY) * scale;
            }

            // Рассчитываем нормали вершин
            var vertexNormals =
                normalCalculator.CalculateVertexNormals(mesh);

            // Z-buffer
            double[,] zBuffer = new double[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    zBuffer[x, y] = double.MaxValue;
                }
            }

            // Обработка треугольников
            foreach (var polygon in mesh.Polygons)
            {
                int ia = polygon.A;
                int ib = polygon.B;
                int ic = polygon.C;

                var a = mesh.Points[ia];
                var b = mesh.Points[ib];
                var c = mesh.Points[ic];

                double ax = screen[ia, 0];
                double ay = screen[ia, 1];

                double bx = screen[ib, 0];
                double by = screen[ib, 1];

                double cx = screen[ic, 0];
                double cy = screen[ic, 1];

                double area =
                    (bx - ax) * (cy - ay) -
                    (by - ay) * (cx - ax);

                if (Math.Abs(area) < 1e-10)
                    continue;

                // Границы треугольника
                int minScreenX = Math.Max(
                    0, (int)Math.Floor(Math.Min(ax, Math.Min(bx, cx)))
                );

                int maxScreenX = Math.Min(
                    width - 1,
                    (int)Math.Ceiling(Math.Max(ax, Math.Max(bx, cx)))
                );

                int minScreenY = Math.Max(
                    0, (int)Math.Floor(Math.Min(ay, Math.Min(by, cy)))
                );

                int maxScreenY = Math.Min(
                    height - 1,
                    (int)Math.Ceiling(Math.Max(ay, Math.Max(by, cy)))
                );

                // Перебор пикселей внутри треугольника
                for (int y = minScreenY; y <= maxScreenY; y++)
                {
                    for (int x = minScreenX; x <= maxScreenX; x++)
                    {
                        double px = x + 0.5;
                        double py = y + 0.5;

                        double w1 =
                            ((bx - px) * (cy - py) -
                             (by - py) * (cx - px)) / area;

                        double w2 =
                            ((cx - px) * (ay - py) -
                             (cy - py) * (ax - px)) / area;

                        double w3 = 1.0 - w1 - w2;

                        if (w1 < 0 || w2 < 0 || w3 < 0)
                            continue;

                        // Интерполяция координат поверхности
                        Vector3D position = new Vector3D(
                            w1 * a.X + w2 * b.X + w3 * c.X,
                            w1 * a.Y + w2 * b.Y + w3 * c.Y,
                            w1 * a.Z + w2 * b.Z + w3 * c.Z
                        );

                        // Проверка глубины
                        double dx = cameraPosition.X - position.X;
                        double dy = cameraPosition.Y - position.Y;
                        double dz = cameraPosition.Z - position.Z;

                        double depth =
                            dx * dx + dy * dy + dz * dz;

                        if (depth >= zBuffer[x, y])
                            continue;

                        zBuffer[x, y] = depth;

                        // Направление на источник света
                        Vector3D lightDirection = new Vector3D(
                            lightPosition.X - position.X,
                            lightPosition.Y - position.Y,
                            lightPosition.Z - position.Z
                        ).Normalize();

                        // Направление на камеру
                        Vector3D pixelViewDirection = new Vector3D(
                            cameraPosition.X - position.X,
                            cameraPosition.Y - position.Y,
                            cameraPosition.Z - position.Z
                        ).Normalize();

                        // Интерполяция нормалей вершин
                        Vector3D interpolatedNormal = (
                            vertexNormals[ia] * w1 +
                            vertexNormals[ib] * w2 +
                            vertexNormals[ic] * w3
                        ).Normalize();

                        // Ориентация нормали относительно камеры
                        if (Vector3D.Dot(
                            interpolatedNormal,
                            pixelViewDirection) < 0)
                        {
                            interpolatedNormal =
                                interpolatedNormal * -1.0;
                        }

                        // Расчёт освещённости
                        double intensity = reflectionModel.Calculate(
                            interpolatedNormal,
                            lightDirection,
                            pixelViewDirection
                        );

                        double adjustedIntensity = Math.Clamp(
                            intensity * 0.65,
                            0.0,
                            1.0
                        );

                        int brightness = (int)(adjustedIntensity * 255);

                        Color color = Color.FromArgb(
                            brightness,
                            brightness,
                            brightness
                        );

                        bitmap.SetPixel(x, y, color);
                    }
                }
            }

            return bitmap;
        }
    }
}
    