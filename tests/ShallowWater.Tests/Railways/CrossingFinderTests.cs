using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public sealed class CrossingFinderTests
    {
        private const double Tolerance = 0.001;
        private const double Slant = 1;

        private static Crossing CrossingOf(Crosser road)
        {
            var railway = Lines.RunningNorthAt(Lines.HighBankMetres);
            return CrossingFinder.Of(railway, new[] { road }).Single();
        }

        [Test]
        public void FindsWhereTheRoadCrosses()
        {
            var crossing = CrossingOf(Lines.RoadRunningEast());
            Assert.That(crossing.Along, Is.EqualTo(Lines.RoadCrossesAtNorth).Within(Tolerance));
        }

        [Test]
        public void SquareCrossingHasNoSkew()
        {
            var crossing = CrossingOf(Lines.RoadRunningEast());
            Assert.That(crossing.Skew, Is.EqualTo(0).Within(Tolerance));
        }

        [Test]
        public void SlantingRoadReachesFurtherAlong()
        {
            var square = CrossingOf(Lines.RoadRunningEast());
            var slanting = CrossingOf(Lines.RoadSlanting(Slant));
            Assert.That(slanting.HalfAlongMetres, Is.GreaterThan(square.HalfAlongMetres));
            Assert.That(slanting.Skew, Is.EqualTo(Slant).Within(Tolerance));
        }

        [Test]
        public void RailwayNeverCrossesItself()
        {
            var railway = Lines.RunningNorthAt(Lines.HighBankMetres);
            var crossings = CrossingFinder.Of(railway, Crossers.OfRailways(new[] { railway }));
            Assert.That(crossings, Is.Empty);
        }
    }
}
