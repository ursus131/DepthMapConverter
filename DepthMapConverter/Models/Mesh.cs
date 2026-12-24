using System.Collections.Generic;


namespace DepthMapConverter.Models
{
    public class Mesh
    {
        public List<Point> Points { get; set; }
        public List<Polygon> Polygons { get; set; }

        public Mesh()
        {
            Points = new List<Point>();
            Polygons = new List<Polygon>();
        }
    }
}
