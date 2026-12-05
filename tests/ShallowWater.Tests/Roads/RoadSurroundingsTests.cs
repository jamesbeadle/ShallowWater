using System.Collections.Generic;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Roads;

namespace ShallowWater.Tests
{
    public sealed class RoadSurroundingsTests
    {
        private const double StreetLengthMetres = 100;
        private const double HalfWayMetres = 50;
        private const double TownReachMetres = 500;
        private const double RightHandSide = 1;
        private const int FirstRoad = 0;

        private static readonly GroundLine Line = new GroundLine(new[] { new GroundPoint(0, 0), new GroundPoint(StreetLengthMetres, 0) });

        private static readonly Area Town = new Area(
            new GroundRing(new[]
            {
                new GroundPoint(-TownReachMetres, -TownReachMetres),
                new GroundPoint(TownReachMetres, -TownReachMetres),
                new GroundPoint(TownReachMetres, TownReachMetres),
                new GroundPoint(-TownReachMetres, TownReachMetres),
            }),
            new List<GroundRing>());

        private static Roadside RoadsideOf(RoadClass roadClass, IReadOnlyList<Area> villages)
        {
            var road = new Road(Line, roadClass, FirstRoad);
            var surroundings = new RoadSurroundings(new RoadsideClearings(), villages);
            return surroundings.RoadsideAt(road, HalfWayMetres, RightHandSide);
        }

        [Test]
        public void TownStreetHasAPavement()
        {
            Assert.That(RoadsideOf(RoadClasses.Minor, new[] { Town }), Is.EqualTo(Roadside.Street));
        }

        [Test]
        public void CountryRoadHasAHedgerow()
        {
            Assert.That(RoadsideOf(RoadClasses.Minor, new Area[0]), Is.EqualTo(Roadside.Hedgerow));
        }

        [Test]
        public void CourtHasBareEdges()
        {
            Assert.That(RoadsideOf(RoadClasses.Court, new[] { Town }), Is.EqualTo(Roadside.Cleared));
        }
    }
}
