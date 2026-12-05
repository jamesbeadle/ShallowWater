using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class BaulkTests
    {
        private const int CornersOfATriangle = 3;
        private const int TrianglesOfABox = 12;
        private const double Inward = 0;
        private const int First = 0;
        private const int Second = 1;
        private const int Third = 2;
        private static readonly WorldPoint Heel = new WorldPoint(0, 1, 0);
        private static readonly WorldPoint Tail = new WorldPoint(3, 1.2, 4);
        private static readonly WorldPoint Heart = new WorldPoint(1.5, 1.1, 2);

        private Shape beam;

        [SetUp]
        public void SawTheBeam()
        {
            beam = Baulk.Tapered(Heel, Tail, Scantling.Square(0.3), new Scantling(0.2, 0.4));
        }

        [Test]
        public void IsClosedOnEverySide()
        {
            var corners = beam.Triangles;
            Assert.That(corners.Count, Is.EqualTo(TrianglesOfABox * CornersOfATriangle));
        }

        [Test]
        public void EveryFaceLooksOutward()
        {
            var corners = beam.Triangles;
            var triangles = Enumerable.Range(First, corners.Count / CornersOfATriangle);
            Assert.That(triangles.All(triangle => OutwardLeanOf(triangle) > Inward), Is.True);
        }

        private double OutwardLeanOf(int triangle)
        {
            var first = CornerOf(triangle, First);
            var second = CornerOf(triangle, Second);
            var third = CornerOf(triangle, Third);
            var oneEdge = Offset.Between(first, second);
            var normal = oneEdge.Cross(Offset.Between(first, third));
            return normal.Dot(Offset.Between(Heart, first));
        }

        private WorldPoint CornerOf(int triangle, int corner)
        {
            var index = beam.Triangles[triangle * CornersOfATriangle + corner];
            return beam.Points[index];
        }
    }
}
