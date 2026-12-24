using DepthMapConverter.Models;

namespace DepthMapConverter.Rendering
{
    public interface ReflectionModel
    {
        string Name { get; }

        double Calculate(
            Vector3D normal,
            Vector3D lightDirection,
            Vector3D viewDirection
        );
    }
}