using System;
using DepthMapConverter.Models;

namespace DepthMapConverter.Rendering
{
    public class TorranceSparrowModel : ReflectionModel
    {
        public string Name => "Торренс–Сперроу";

        public double Roughness { get; set; } = 0.5;
        public double Fresnel { get; set; } = 0.8;

        public double Calculate(
            Vector3D normal,
            Vector3D lightDirection,
            Vector3D viewDirection)
        {
            Vector3D n = normal.Normalize();
            Vector3D l = lightDirection.Normalize();
            Vector3D v = viewDirection.Normalize();

            double ndotl = Math.Max(0.0, Vector3D.Dot(n, l));
            double ndotv = Math.Max(0.0, Vector3D.Dot(n, v));

            if (ndotl <= 0.0 || ndotv <= 0.0)
                return 0.0;

            Vector3D h = (l + v).Normalize();

            double ndoth = Math.Max(0.0, Vector3D.Dot(n, h));
            double vdoth = Math.Max(0.0, Vector3D.Dot(v, h));

            double alpha = Math.Max(0.05, Roughness * Roughness);
            double alphaSquared = alpha * alpha;

            double denominator =
                ndoth * ndoth * (alphaSquared - 1.0) + 1.0;

            double distribution =
                alphaSquared /
                (Math.PI * denominator * denominator);

            double geometry = Math.Min(
                1.0,
                Math.Min(
                    2.0 * ndoth * ndotv / vdoth,
                    2.0 * ndoth * ndotl / vdoth
                )
            );

            double fresnel =
                Fresnel +
                (1.0 - Fresnel) * Math.Pow(1.0 - vdoth, 5.0);

            double specular =
                (distribution * geometry * fresnel) /
                (4.0 * ndotv * ndotl);

            return Math.Clamp(specular, 0.0, 1.0);
        }
    }
}