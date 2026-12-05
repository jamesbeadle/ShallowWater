using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class TrianglePortionsTests
    {
        private const int MostTriangles = 2;
        private static readonly int[] FiveTrianglesSharingPoints = { 0, 1, 2, 2, 1, 3, 3, 4, 5, 5, 4, 6, 6, 7, 8 };

        [Test]
        public void NoPortionIsTooLarge()
        {
            var portions = TrianglePortions.NoLargerThan(FiveTrianglesSharingPoints, MostTriangles);
            var sizes = portions.Select(CornerCount);
            Assert.That(sizes, Is.EqualTo(new[] { 6, 6, 3 }));
        }

        [Test]
        public void EveryCornerKeepsItsPoint()
        {
            var portions = TrianglePortions.NoLargerThan(FiveTrianglesSharingPoints, MostTriangles);
            var corners = portions.SelectMany(portion => portion.Triangles.Select(place => portion.Points[place]));
            Assert.That(corners, Is.EqualTo(FiveTrianglesSharingPoints));
        }

        [Test]
        public void SharedPointIsKeptOnce()
        {
            var portions = TrianglePortions.NoLargerThan(FiveTrianglesSharingPoints, MostTriangles);
            var first = portions.First();
            Assert.That(first.Points, Is.EqualTo(new[] { 0, 1, 2, 3 }));
        }

        private static int CornerCount(TrianglePortion portion)
        {
            var corners = portion.Triangles;
            return corners.Count;
        }
    }
}
