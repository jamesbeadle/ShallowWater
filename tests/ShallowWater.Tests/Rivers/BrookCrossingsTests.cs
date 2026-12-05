using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class BrookCrossingsTests
    {
        private const double RoadAtEast = 120;
        private const double RoadHalfWidthMetres = 4;
        private const double FootpathAtEast = 60;
        private const double FarSouth = 0;
        private const double FarNorth = 600;
        private const double BesideTheBrookMetres = 0.2;
        private const int MouthsOfOneCulvert = 2;

        private RiverSystem system;
        private List<Footbridge> bridges;
        private WaterLines barred;

        [SetUp]
        public void CrossTheBrook()
        {
            var road = new Covering(NorthwardAt(RoadAtEast), RoadHalfWidthMetres);
            system = RiverSystem.Of(new[] { Waters.RiverRunningNorth(), Waters.BrookFromTheEast() }, new[] { road });
            bridges = Footbridges.Over(system, new[] { NorthwardAt(FootpathAtEast) });
            barred = new WaterLines();
            BrookBarriers.AddTo(barred, system, bridges);
        }

        [Test]
        public void RoadCutsTheBrook()
        {
            var pieces = system.Reaches.Where(reach => reach.IsCulverted).ToList();
            var mouths = pieces.SelectMany(piece => piece.Mouths);
            Assert.That(pieces.Count, Is.EqualTo(MouthsOfOneCulvert));
            Assert.That(mouths.Count(), Is.EqualTo(MouthsOfOneCulvert));
        }

        [Test]
        public void NoWaterUnderTheRoad()
        {
            var culverted = system.Reaches.Where(reach => reach.IsCulverted);
            var centres = culverted.SelectMany(reach => reach.Stations).Select(station => station.Centre);
            var underTheRoad = centres.Where(centre => System.Math.Abs(centre.East - RoadAtEast) < RoadHalfWidthMetres);
            Assert.That(underTheRoad.Any(), Is.False);
        }

        [Test]
        public void HeadwallIsBrick()
        {
            var shapes = RiverShapes.Of(system).BySurface;
            Assert.That(shapes.ContainsKey(Surface.Brickwork), Is.True);
            Assert.That(shapes.ContainsKey(Surface.Voussoirs), Is.True);
            Assert.That(shapes.ContainsKey(Surface.CulvertShadow), Is.True);
        }

        [Test]
        public void FootpathGetsItsFootbridge()
        {
            Assert.That(bridges.Count, Is.EqualTo(1));
            var deck = bridges[0].Deck;
            Assert.That(deck.Length, Is.GreaterThan(Waters.BrookWidthMetres));
        }

        [Test]
        public void BrookStopsAWalker()
        {
            var north = Waters.BrookMeetsTheRiverAtNorth + BesideTheBrookMetres;
            Assert.That(barred.IsCovering(new GroundPoint(FootpathAtEast + RoadAtEast, north)), Is.True);
            Assert.That(barred.IsCovering(new GroundPoint(FootpathAtEast, north)), Is.False);
            Assert.That(barred.IsCovering(new GroundPoint(RoadAtEast, north)), Is.False);
        }

        [Test]
        public void ReedsGrowBelowTheMeadow()
        {
            var banks = RiverBanks.Of(system, new GroundLine[0]);
            var tufts = banks.SelectMany(bank => MarginPlanting.Along(bank, bank.Habits, bank.GrowthAt)).ToList();
            Assert.That(tufts.Any(), Is.True);
            var feet = tufts.Select(tuft => tuft.Foot);
            Assert.That(feet.All(foot => foot.Height <= RiverHeights.MeadowMetres), Is.True);
        }

        private static GroundLine NorthwardAt(double east)
        {
            return new GroundLine(new[] { new GroundPoint(east, FarSouth), new GroundPoint(east, FarNorth) });
        }
    }
}
