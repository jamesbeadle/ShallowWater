using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public sealed class RailwayWorksTests
    {
        private const double ViaductReachMetres = 100;
        private const int EarthworkEitherSide = 2;

        [Test]
        public void HighLineBridgesTheRoad()
        {
            var works = Lines.WorksAt(Lines.HighBankMetres);
            var arcade = works.Arcades.Single();
            Assert.That(arcade.Reach.IsAround(Lines.RoadCrossesAtNorth), Is.True);
            Assert.That(works.Overbridges, Is.Empty);
        }

        [Test]
        public void RoadBridgesTheCutting()
        {
            var works = Lines.WorksAt(Lines.DeepCuttingMetres);
            var overbridges = works.Overbridges;
            Assert.That(overbridges.Count, Is.EqualTo(1));
            Assert.That(works.Arcades, Is.Empty);
        }

        [Test]
        public void LevelCrossingBuildsNothing()
        {
            var works = Lines.WorksAt(TrackBed.OnTheGroundMetres);
            Assert.That(works.Arcades, Is.Empty);
            Assert.That(works.Overbridges, Is.Empty);
        }

        [Test]
        public void EarthworksStopAtTheBridge()
        {
            var works = Lines.WorksAt(Lines.HighBankMetres);
            var earthworks = works.Earthworks.ToList();
            var arcade = works.Arcades.Single();
            Assert.That(earthworks.Count, Is.EqualTo(EarthworkEitherSide));
            var before = earthworks.First();
            var after = earthworks.Last();
            Assert.That(before.EndsAlong, Is.EqualTo(arcade.StartsAlong));
            Assert.That(after.StartsAlong, Is.EqualTo(arcade.EndsAlong));
        }

        [Test]
        public void ViaductTakesInTheRoad()
        {
            var viaduct = Span.Around(Lines.RoadCrossesAtNorth, ViaductReachMetres);
            var works = Lines.WorksAt(Lines.HighBankMetres, viaduct);
            var arcade = works.Arcades.Single();
            Assert.That(arcade.ArchCount, Is.GreaterThan(1));
            Assert.That(arcade.Archways.Count(archway => archway.Reach.IsAround(Lines.RoadCrossesAtNorth)), Is.EqualTo(1));
        }

        [Test]
        public void PiersStandBetweenArches()
        {
            var viaduct = Span.Around(Lines.RoadCrossesAtNorth, ViaductReachMetres);
            var arcade = Lines.WorksAt(Lines.HighBankMetres, viaduct).Arcades.Single();
            Assert.That(arcade.Piers.All(pier => pier.HasLength), Is.True);
            Assert.That(arcade.Piers.Count(), Is.EqualTo(arcade.ArchCount + 1));
        }
    }
}
