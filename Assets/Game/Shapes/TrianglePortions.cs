using System;
using System.Collections.Generic;

namespace ShallowWater.Game.Shapes
{
    public static class TrianglePortions
    {
        private const int CornersInATriangle = 3;

        public static List<TrianglePortion> NoLargerThan(IReadOnlyList<int> triangles, int mostTriangles)
        {
            var mostCorners = mostTriangles * CornersInATriangle;
            var portions = new List<TrianglePortion>();
            for (var first = 0; first < triangles.Count; first += mostCorners) portions.Add(PortionFrom(triangles, first, mostCorners));
            return portions;
        }

        private static TrianglePortion PortionFrom(IReadOnlyList<int> triangles, int first, int mostCorners)
        {
            var portion = new TrianglePortion();
            var end = Math.Min(first + mostCorners, triangles.Count);
            for (var corner = first; corner < end; corner++) portion.AddCorner(triangles[corner]);
            return portion;
        }
    }
}
