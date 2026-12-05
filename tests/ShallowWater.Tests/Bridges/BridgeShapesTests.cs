using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class BridgeShapesTests
    {
        private const double Level = 0;
        private const double SteepestRampRiseForEachMetre = 0.15;
        private const double Tolerance = 1e-6;
        private static readonly Pound Canal = TracedMap.Pound();
        private static readonly SurfaceShapes Built = BridgeShapes.Of(Canal, TracedMap.Bridges(Canal));

        [TestCase(Surface.Water)]
        [TestCase(Surface.Towpath)]
        [TestCase(Surface.PavedTowpath)]
        [TestCase(Surface.Grass)]
        [TestCase(Surface.Bank)]
        [TestCase(Surface.Lane)]
        [TestCase(Surface.Road)]
        [TestCase(Surface.MainRoad)]
        public void GroundFacesTheSky(Surface surface)
        {
            var upwardness = Facing.Upwardness(Built.BySurface[surface]);
            Assert.That(upwardness.Min(), Is.GreaterThan(Level), FlatGroundFaces().ToString());
            Assert.That(FlatGroundFaces(), Is.GreaterThan(Level));
        }

        [Test]
        public void SoffitFacesTheWater()
        {
            Assert.That(Facing.Upwardness(Built.BySurface[Surface.ArchSoffit]).Max(), Is.LessThan(Level));
        }

        [Test]
        public void RampsMeetTheirRoads()
        {
            foreach (var site in TracedMap.Bridges(Canal))
            {
                var deck = DeckLine.Over(site, new BridgeFrame(Canal, site.Along));
                Assert.That(deck.Stations.First().HeightMetres, Is.EqualTo(site.FootMetres).Within(Tolerance), site.Entry.Title);
                Assert.That(deck.Stations.Last().HeightMetres, Is.EqualTo(site.FootMetres).Within(Tolerance), site.Entry.Title);
                Assert.That(deck.Stations.Max(station => station.HeightMetres), Is.EqualTo(BridgeForm.CrownMetres).Within(Tolerance));
            }
        }

        [Test]
        public void RampsAreGentleEnough()
        {
            foreach (var site in TracedMap.Bridges(Canal))
            {
                var stations = DeckLine.Over(site, new BridgeFrame(Canal, site.Along)).Stations;
                for (var index = 1; index < stations.Count; index++)
                {
                    var rise = System.Math.Abs(stations[index].HeightMetres - stations[index - 1].HeightMetres);
                    var run = stations[index].Centre.DistanceTo(stations[index - 1].Centre);
                    Assert.That(rise / run, Is.LessThan(SteepestRampRiseForEachMetre), site.Entry.Title);
                }
            }
        }

        [Test]
        public void ParapetsStandAboveTheRoad()
        {
            var site = TracedMap.Bridges(Canal).First();
            var frame = new BridgeFrame(Canal, site.Along);
            var wall = new BridgeWall(site, frame, DeckLine.Over(site, frame), BridgeWall.Downstream);
            foreach (var station in WallStations.All) Assert.That(wall.TopAt(station), Is.GreaterThan(wall.DeckAt(station)));
        }

        private static double FlatGroundFaces()
        {
            var line = new GroundLine(new[] { new GroundPoint(0, 0), new GroundPoint(0, 1) });
            return Facing.Upwardness(Ribbon.Along(line, Band.Flat(Surface.Grass, 1, Level))).Min();
        }
    }
}
