using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Tests
{
    public sealed class RiverSystemTests
    {
        private const double Tolerance = 0.01;
        private const double WellUpTheBrookMetres = 100;

        private Watercourse river;
        private Reach riverReach;
        private Reach brookReach;

        [SetUp]
        public void JoinTheBrookToTheRiver()
        {
            river = Waters.RiverRunningNorth();
            var system = RiverSystem.Of(new[] { river, Waters.BrookFromTheEast() });
            riverReach = system.Reaches.Single(reach => reach.Water.IsARiver);
            brookReach = system.Reaches.Single(reach => reach.Water.IsABrook);
        }

        [Test]
        public void BrookStopsAtTheBank()
        {
            var mouth = brookReach.Stations[0].Centre;
            Assert.That(river.Line.DistanceTo(mouth), Is.EqualTo(river.ReachMetres).Within(Tolerance));
        }

        [Test]
        public void BankOpensForTheBrook()
        {
            var opened = riverReach.Stations.Where(station => station.IsOpenOn(RiverSection.RightSide)).ToList();
            Assert.That(opened, Is.Not.Empty);
            Assert.That(opened.All(station => IsBesideTheMouth(station)), Is.True);
        }

        [Test]
        public void FarBankStaysWhole()
        {
            Assert.That(riverReach.Stations.Any(station => station.IsOpenOn(RiverSection.LeftSide)), Is.False);
        }

        [Test]
        public void BrookFallsToTheRiver()
        {
            var mouth = brookReach.Stations[0];
            var upstream = brookReach.Stations.First(station => station.Along > WellUpTheBrookMetres);
            Assert.That(mouth.WaterMetres, Is.EqualTo(river.WaterMetres).Within(Tolerance * 2));
            Assert.That(upstream.WaterMetres, Is.GreaterThan(mouth.WaterMetres));
        }

        [Test]
        public void OpenBankLiesAtWaterLevel()
        {
            var opened = riverReach.Stations.First(station => station.IsOpenOn(RiverSection.RightSide));
            var section = RiverSection.Across(river, opened);
            Assert.That(section[RiverSection.RightBankTop].Height, Is.EqualTo(river.WaterMetres));
        }

        private bool IsBesideTheMouth(Station station)
        {
            var brook = brookReach.Water;
            var fromTheMouth = System.Math.Abs(station.Centre.North - Waters.BrookMeetsTheRiverAtNorth);
            return fromTheMouth <= brook.ReachMetres * 2;
        }
    }
}
