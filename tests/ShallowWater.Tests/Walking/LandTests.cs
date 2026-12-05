using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class LandTests
    {
        private const double BarnSouthMetres = 104;
        private const double BarnHalfDiagonalMetres = 10;
        private const double WalkerWestOfTheCornerMetres = 4;
        private const double WalkSeconds = 6;
        private static readonly GroundPoint SouthCorner = new GroundPoint(Towpath.MeadowEastMetres, BarnSouthMetres);

        [Test]
        public void SlidesAlongASlantedWall()
        {
            var land = Towpath.Behind(new[] { BarnSetCornerOn() });
            var start = SouthCorner + Towpath.West * WalkerWestOfTheCornerMetres;
            var walker = new Walker(start, Towpath.FacingNorth);
            Ticks.For(WalkSeconds, step => walker.Stride(step, Towpath.North, false, land, Tether.None));
            var moved = walker.Position - start;
            Assert.That(moved.Dot(Towpath.West), Is.GreaterThan(WalkingPace.BodyRadiusMetres));
            Assert.That(moved.Dot(Towpath.North), Is.GreaterThan(WalkerWestOfTheCornerMetres));
            Assert.That(land.IsOpen(walker.Position), Is.True);
        }

        [Test]
        public void StopsSquareToAWall()
        {
            var land = Towpath.Behind(new[] { BarnSetCornerOn() });
            var east = new GroundPoint(1, 1).Normalised;
            var start = SouthCorner + new GroundPoint(-BarnHalfDiagonalMetres, 0);
            var walker = new Walker(start, east.Bearing);
            Ticks.For(WalkSeconds, step => walker.Stride(step, east, false, land, Tether.None));
            var moved = walker.Position - start;
            Assert.That(moved.Dot(east.RightAngleClockwise), Is.EqualTo(0).Within(WalkingPace.BodyRadiusMetres));
            Assert.That(walker.SpeedMetresPerSecond, Is.LessThan(WalkingPace.StandingStillMetresPerSecond));
        }

        private static GroundRing BarnSetCornerOn()
        {
            var west = SouthCorner + new GroundPoint(-BarnHalfDiagonalMetres, BarnHalfDiagonalMetres);
            var north = SouthCorner + new GroundPoint(0, BarnHalfDiagonalMetres * 2);
            var east = SouthCorner + new GroundPoint(BarnHalfDiagonalMetres, BarnHalfDiagonalMetres);
            return new GroundRing(new[] { SouthCorner, west, north, east });
        }
    }
}
