using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public static class Facing
    {
        private const int CornersOfATriangle = 3;
        private const double Sliver = 1e-9;

        public static IReadOnlyList<double> Upwardness(Shape shape)
        {
            var corners = shape.Triangles;
            var triangles = Enumerable.Range(0, corners.Count / CornersOfATriangle);
            return triangles.Select(triangle => UpwardnessOf(shape, triangle * CornersOfATriangle)).Where(upward => System.Math.Abs(upward) > Sliver).ToList();
        }

        private static double UpwardnessOf(Shape shape, int first)
        {
            var corner = shape.Points[shape.Triangles[first]];
            var second = Offset.Between(corner, shape.Points[shape.Triangles[first + 1]]);
            var third = Offset.Between(corner, shape.Points[shape.Triangles[first + 2]]);
            return second.Northward * third.Eastward - second.Eastward * third.Northward;
        }
    }
}
