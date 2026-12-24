using System;
using DepthMapConverter.Models;

namespace DepthMapConverter.Rendering
{
    public class LambertModel : ReflectionModel
    {
        public string Name => "Ламберт";

        public double Calculate(
            Vector3D normal,
            Vector3D lightDirection,
            Vector3D viewDirection)
        {
            Vector3D n = normal.Normalize();
            Vector3D l = lightDirection.Normalize();

            double diffuse = Vector3D.Dot(n, l);

            return Math.Max(0.0, diffuse);
        }
    }
}