using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Obstructions;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public sealed class StopNarrowsTests
    {
        private const double Tolerance = 1e-9;
        private const double OnTheCentreLine = 0;

        private CanalPound pound;
        private SurfaceShapes narrows;

        [SetUp]
        public void DropThePlanks()
        {
            pound = StraightCut.HeadingNorth();
            narrows = StopNarrows.Planked(pound);
        }

        [Test]
        public void LeavesThePoundClear()
        {
            Assert.That(StraightCut.PointsOf(narrows).Max(point => point.North), Is.LessThanOrEqualTo(pound.PlanksAlong + Tolerance));
        }

        [Test]
        public void PlanksStandAboveTheWater()
        {
            var planks = StraightCut.PointsOf(narrows, Surface.Timber);
            Assert.That(planks.Max(point => point.Height), Is.GreaterThan(Heights.WaterMetres));
        }

        [Test]
        public void PlanksBridgeTheNarrows()
        {
            var planks = StraightCut.PointsOf(narrows, Surface.Timber).ToList();
            var brickwork = StraightCut.PointsOf(narrows, Surface.Brickwork).ToList();
            var gapStarts = brickwork.Where(point => point.East < OnTheCentreLine).Max(point => point.East);
            var gapEnds = brickwork.Where(point => point.East > OnTheCentreLine).Min(point => point.East);
            Assert.That(planks.Min(point => point.East), Is.LessThan(gapStarts));
            Assert.That(planks.Max(point => point.East), Is.GreaterThan(gapEnds));
        }
    }
}
