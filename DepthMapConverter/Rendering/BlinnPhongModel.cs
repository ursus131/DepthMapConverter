using System;
using DepthMapConverter.Models;

namespace DepthMapConverter.Rendering
{
    public class BlinnPhongModel : ReflectionModel
    {
        public string Name => "Фонг–Блинн";

        public double Ambient { get; set; } = 0.15;
        public double Diffuse { get; set; } = 0.65;
        public double Specular { get; set; } = 0.4;
        public double Shininess { get; set; } = 32.0;

        public double Calculate(
            Vector3D normal,
            Vector3D lightDirection,
            Vector3D viewDirection)
        {
            Vector3D n = normal.Normalize();
            Vector3D l = lightDirection.Normalize();
            Vector3D v = viewDirection.Normalize();

            double ndotl = Math.Max(0.0, Vector3D.Dot(n, l));

            double specular = 0.0;

            if (ndotl > 0.0)
            {
                Vector3D h = (l + v).Normalize();

                double ndoth = Math.Max(
                    0.0,
                    Vector3D.Dot(n, h)
                );

                specular = Specular * Math.Pow(ndoth, Shininess);
            }

            double intensity =
                Ambient +
                Diffuse * ndotl +
                specular;

            return Math.Clamp(intensity, 0.0, 1.0);
        }
    }
}