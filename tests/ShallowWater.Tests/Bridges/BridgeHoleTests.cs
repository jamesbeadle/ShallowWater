using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Pound;

namespace ShallowWater.Tests
{
    public sealed class BridgeHoleTests
    {
        private const double Half = 0.5;
        private const double OnTheRoadMetres = 1;
        private static readonly Pound Canal = TracedMap.Pound();

        [Test]
        public void ChimneyClearsTheArch()
        {
            var leeway = ChannelNeck.HoleHalfWidthMetres - BoatSize.BeamMetres * Half;
            var chimneyFoot = Stovepipes.ChimneyFoot;
            var chimneyFromTheKeel = System.Math.Abs(chimneyFoot.East);
            var furthestFromTheCrown = System.Math.Abs(BridgeForm.CrownAcrossMetres) + leeway + chimneyFromTheKeel;
            var chimneyTop = chimneyFoot.Height + Stovepipes.ChimneyTopMetres;
            Assert.That(ArchCurve.SoffitAt(furthestFromTheCrown), Is.GreaterThan(chimneyTop));
        }

        [Test]
        public void ChannelNarrowsUnderEveryBridge()
        {
            foreach (var site in TracedMap.Bridges(Canal))
            {
                var bank = Canal.HalfWidth;
                Assert.That(Canal.HalfWidthAt(site.Along), Is.LessThan(bank), site.Title);
                var pushedWide = Canal.KeptAfloat(new WaterPosition(site.Along, bank));
                Assert.That(pushedWide.Across, Is.EqualTo(ChannelNeck.HoleHalfWidthMetres), site.Title);
            }
        }

        [Test]
        public void ChannelOpensBeyondTheHole()
        {
            foreach (var neck in Canal.Necks)
            {
                var reach = neck.Reach;
                var bank = Canal.HalfWidth;
                Assert.That(neck.HalfWidthAt(reach.From), Is.EqualTo(bank));
                Assert.That(neck.HalfWidthAt(reach.To), Is.EqualTo(bank));
            }
        }

        [Test]
        public void NoMooringUnderABridge()
        {
            var moorings = PoundStretches.Of(Canal).Where(stretch => stretch.IsMooring).Select(stretch => stretch.Span).ToList();
            foreach (var hole in Canal.Necks.Select(neck => neck.Reach))
            {
                var crossed = moorings.Where(mooring => mooring.From < hole.To && mooring.To > hole.From);
                Assert.That(crossed, Is.Empty);
            }
        }

        [Test]
        public void BridgeHolesStandApart()
        {
            var holes = Canal.Necks.OrderBy(neck => neck.Along).Select(neck => neck.Reach).ToList();
            for (var index = 1; index < holes.Count; index++) Assert.That(holes[index].From, Is.GreaterThan(holes[index - 1].To));
        }

        [Test]
        public void RoadBridgesCarryTheirRoads()
        {
            foreach (var site in TracedMap.Bridges(Canal).Where(site => site.CarriesARoad))
            {
                var road = site.Road;
                var onTheCanal = Canal.GroundPointAt(new WaterPosition(site.Along, 0));
                Assert.That(road.At(site.AlongTheRoad, 0).DistanceTo(onTheCanal), Is.LessThan(OnTheRoadMetres), site.Title);
                Assert.That(road.IsCarriedAt(site.AlongTheRoad), Is.True, site.Title);
            }
        }
    }
}
