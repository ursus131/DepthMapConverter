
namespace DepthMapConverter.Models
{
    public class Polygon
    {
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }

        public Polygon(int a, int b, int c)
        {
            A = a;
            B = b;
            C = c;
        }
    }
}
