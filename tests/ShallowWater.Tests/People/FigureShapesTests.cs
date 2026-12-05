using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class FigureShapesTests
    {
        private const double WithinTheHead = 0.03;
        private const int CornersOfATriangle = 3;
        private const double Sideways = 0;
        private static readonly FigurePart[] EveryPart = (FigurePart[])Enum.GetValues(typeof(FigurePart));
        private static readonly Outfit[] EveryOutfit = { Outfit.Askew, Outfit.Farmer };

        [Test]
        public void EveryPartIsDressed([ValueSource(nameof(EveryPart))] FigurePart part)
        {
            foreach (var outfit in EveryOutfit)
            {
                var dressed = FigureShapes.Of(part, outfit);
                var shapes = dressed.BySurface;
                Assert.That(shapes.Count, Is.GreaterThan(0));
            }
        }

        [Test]
        public void OnlyGrangerWearsAScarf()
        {
            var grangersChest = FigureShapes.Of(FigurePart.Chest, Outfit.Askew);
            var farmersChest = FigureShapes.Of(FigurePart.Chest, Outfit.Farmer);
            var grangers = grangersChest.BySurface;
            var farmers = farmersChest.BySurface;
            Assert.That(grangers.Keys, Does.Contain(Surface.Scarf));
            Assert.That(farmers.Keys, Does.Not.Contain(Surface.Scarf));
        }

        [Test]
        public void TheAimingEyeIsDrawn()
        {
            var eye = AskewFace.RightEyeFromTheNeck.From(new WorldPoint(0, 0, 0));
            var head = FigureShapes.Of(FigurePart.Head, Outfit.Askew);
            var irises = head.BySurface[Surface.Eyes];
            var drawn = irises.Points;
            Assert.That(drawn.Min(point => Offset.Between(eye, point).Length), Is.LessThan(WithinTheHead));
        }

        [Test]
        public void TheCoatIsLined()
        {
            var hung = FigureShapes.Of(FigurePart.LeftSkirt, Outfit.Askew);
            var skirt = hung.BySurface[Surface.Coat];
            var corners = skirt.Triangles;
            var leans = Enumerable.Range(0, corners.Count / CornersOfATriangle).Select(triangle => OutwardLeanOf(skirt, triangle)).ToList();
            var aThirdOfThem = leans.Count / 3;
            Assert.That(leans.Count(lean => lean > Sideways), Is.GreaterThan(aThirdOfThem));
            Assert.That(leans.Count(lean => lean < Sideways), Is.GreaterThan(aThirdOfThem));
        }

        private static double OutwardLeanOf(Shape shape, int triangle)
        {
            var first = shape.Points[shape.Triangles[triangle * CornersOfATriangle]];
            var second = shape.Points[shape.Triangles[triangle * CornersOfATriangle + 1]];
            var third = shape.Points[shape.Triangles[triangle * CornersOfATriangle + 2]];
            var normal = Offset.Between(first, second).Cross(Offset.Between(first, third));
            return normal.Dot(new Offset(first.East, Sideways, first.North));
        }
    }
}
