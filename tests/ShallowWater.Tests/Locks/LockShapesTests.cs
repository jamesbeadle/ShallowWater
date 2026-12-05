using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Locks;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public sealed class LockShapesTests
    {
        private const double ProudOfTheTailMetres = 0.05;
        private const double WithinTheWallsMetres = 5.9;
        private const double InsideTheChamberMetres = 10;
        private const double Tolerance = 1e-9;

        private CanalPound pound;
        private SurfaceShapes glascote;

        [SetUp]
        public void BuildTheLock()
        {
            pound = StraightCut.HeadingNorth();
            glascote = LockShapes.Of(pound);
        }

        [Test]
        public void LeavesThePoundClear()
        {
            var overTheWater = StraightCut.PointsOf(glascote).Where(point => Math.Abs(point.East) < WithinTheWallsMetres);
            Assert.That(overTheWater.Min(point => point.North), Is.GreaterThan(pound.LockGatesAlong - ProudOfTheTailMetres));
        }

        [Test]
        public void StandsItsRise()
        {
            var coping = StraightCut.PointsOf(glascote, Surface.Coping);
            Assert.That(coping.Max(point => point.Height), Is.EqualTo(Heights.BankTopMetres + LockMeasures.RiseMetres).Within(Tolerance));
        }

        [Test]
        public void IsBrickTimberAndIron()
        {
            var surfaces = StraightCut.SurfacesOf(glascote);
            Assert.That(surfaces, Is.SupersetOf(new[] { Surface.Brickwork, Surface.Coping, Surface.Timber, Surface.Iron, Surface.WhiteLead }));
        }

        [Test]
        public void HoldsBackTheUpperPound()
        {
            var heldBack = StraightCut.PointsOf(glascote, Surface.Water);
            Assert.That(heldBack.Min(point => point.Height), Is.EqualTo(LockMeasures.UpperWaterMetres).Within(Tolerance));
        }

        [Test]
        public void StopsAWalker()
        {
            var inTheChamber = new GroundPoint(0, pound.LockGatesAlong + InsideTheChamberMetres);
            Assert.That(LockShapes.Footings(pound).Any(footing => footing.IsAround(inTheChamber)), Is.True);
        }
    }
}
