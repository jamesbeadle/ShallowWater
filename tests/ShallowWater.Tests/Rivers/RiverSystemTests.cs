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
        private const int TheRiver = 0;
        private const int TheBrook = 1;

        private Watercourse river;
        private Reach riverReach;
        private Reach brookReach;

        [SetUp]
        public void JoinBrookAndRiver()
        {
            river = Waters.RiverRunningNorth();
            var system = RiverSystem.Of(new[] { river, Waters.BrookFromTheEast() });
            riverReach = system.Reaches[TheRiver];
            brookReach = system.Reaches[TheBrook];
        }

        [Test]
        public void BrookStopsAtTheBank()
        {
            var mouth = brookReach.Stations[0].Centre;
            var line = river.Line;
            var fromTheRiver = line.DistanceTo(mouth);
            Assert.That(fromTheRiver, Is.EqualTo(river.ReachMetres).Within(Tolerance));
        }

        [Test]
        public void BankOpensForTheBrook()
        {
            var opened = riverReach.Stations.Where(station => station.IsOpenOn(RiverSection.RightSide)).ToList();
            Assert.That(opened.Any(), Is.True);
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
        public void OpenBankIsWater()
        {
            var opened = riverReach.Stations.First(station => station.IsOpenOn(RiverSection.RightSide));
            var section = RiverSection.Across(river, opened);
            Assert.That(section[RiverSection.RightBankTop].Height, Is.EqualTo(river.WaterMetres));
        }

        private bool IsBesideTheMouth(Station station)
        {
            var brook = brookReach.Water;
            var centre = station.Centre;
            var fromTheMouth = System.Math.Abs(centre.North - Waters.BrookMeetsTheRiverAtNorth);
            return fromTheMouth <= brook.ReachMetres * 2;
        }
    }
}
