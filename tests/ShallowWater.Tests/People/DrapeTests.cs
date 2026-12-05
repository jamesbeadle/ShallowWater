using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class DrapeTests
    {
        private const double ProudMetres = 0.01;
        private const int Columns = 4;
        private static readonly BodyForm Body = new BodyForm(new[] { new BodySection(0, 0.13, 0.17, 0.12), new BodySection(0.3, 0.15, 0.2, 0.14) });
        private static readonly DrapeRow[] Pocket = { new DrapeRow(0.1, 1.2, 1.9), new DrapeRow(0.15, 1.2, 1.9), new DrapeRow(0.2, 1.2, 1.9) };

        private Shape patch;

        [SetUp]
        public void LayThePatch()
        {
            patch = Drape.Over(Body, Pocket, ProudMetres, Columns);
        }

        [Test]
        public void LiesProudOfTheBody()
        {
            Assert.That(patch.Points.Max(ProudOfTheBody), Is.EqualTo(ProudMetres).Within(ProudMetres / 100));
        }

        [Test]
        public void TucksItsEdgesUnder()
        {
            var firstCorner = patch.Points[0];
            Assert.That(ProudOfTheBody(firstCorner), Is.LessThan(0));
        }

        private static double ProudOfTheBody(WorldPoint point)
        {
            var around = Math.Atan2(point.North, point.East);
            var fromTheMiddle = Math.Sqrt(point.East * point.East + point.North * point.North);
            return fromTheMiddle - Body.RadiusAt(point.Height, around);
        }
    }
}
