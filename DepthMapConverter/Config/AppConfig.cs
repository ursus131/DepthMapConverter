namespace DepthMapConverter.Config
{
    public class AppConfig
    {
        public InputConfig Input { get; set; } = new();
        public OutputConfig Output { get; set; } = new();
        public string ReflectionModel { get; set; } = "Lambert";

        public LightConfig Light { get; set; } = new();
        public CameraConfig Camera { get; set; } = new();
    }

    public class InputConfig
    {
        public string File { get; set; } = "DepthMap_14.dat";
    }

    public class OutputConfig
    {
        public string File { get; set; } = "result.stl";
        public string Format { get; set; } = "STL";
    }

    public class LightConfig
    {
        public double X { get; set; } = 0.0;
        public double Y { get; set; } = 0.0;
        public double Z { get; set; } = 1.0;
    }

    public class CameraConfig
    {
        public double X { get; set; } = 0.0;
        public double Y { get; set; } = 0.0;
        public double Z { get; set; } = 100.0;
    }
}