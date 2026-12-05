using System.Collections.Generic;

namespace ShallowWater.Game.Shapes
{
    public sealed class TrianglePortion
    {
        private readonly Dictionary<int, int> placeOfPoint = new Dictionary<int, int>();
        private readonly List<int> points = new List<int>();
        private readonly List<int> triangles = new List<int>();

        public IReadOnlyList<int> Points => points;
        public IReadOnlyList<int> Triangles => triangles;

        public void AddCorner(int point)
        {
            var isKept = placeOfPoint.TryGetValue(point, out var place);
            if (!isKept) place = Keep(point);
            triangles.Add(place);
        }

        private int Keep(int point)
        {
            var place = points.Count;
            placeOfPoint[point] = place;
            points.Add(point);
            return place;
        }
    }
}
