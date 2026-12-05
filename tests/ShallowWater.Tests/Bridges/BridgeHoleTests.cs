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
            var chimneyFromTheKeel = System.Math.Abs(Stovepipes.ChimneyFoot.East);
            var furthestFromTheCrown = System.Math.Abs(BridgeForm.CrownAcrossMetres) + leeway + chimneyFromTheKeel;
            var chimneyTop = Stovepipes.ChimneyFoot.Height + Stovepipes.ChimneyTopMetres;
            Assert.That(ArchCurve.SoffitAt(furthestFromTheCrown), Is.GreaterThan(chimneyTop));
        }

        [Test]
        public void ChannelNarrowsUnderEveryBridge()
        {
            foreach (var site in TracedMap.Bridges(Canal))
            {
                Assert.That(Canal.HalfWidthAt(site.Along), Is.LessThan(Canal.HalfWidth), site.Entry.Title);
                var pushedWide = Canal.KeptAfloat(new WaterPosition(site.Along, Canal.HalfWidth));
                Assert.That(pushedWide.Across, Is.EqualTo(ChannelNeck.HoleHalfWidthMetres), site.Entry.Title);
            }
        }

        [Test]
        public void ChannelOpensBeyondTheHole()
        {
            foreach (var neck in Canal.Necks)
            {
                Assert.That(neck.HalfWidthAt(neck.Reach.From), Is.EqualTo(Canal.HalfWidth));
                Assert.That(neck.HalfWidthAt(neck.Reach.To), Is.EqualTo(Canal.HalfWidth));
            }
        }

        [Test]
        public void NoMooringUnderABridge()
        {
            var moorings = PoundStretches.Of(Canal).Where(stretch => stretch.IsMooring).ToList();
            foreach (var neck in Canal.Necks)
            {
                var crossed = moorings.Where(mooring => mooring.Span.From < neck.Reach.To && mooring.Span.To > neck.Reach.From);
                Assert.That(crossed, Is.Empty);
            }
        }

        [Test]
        public void BridgeHolesStandApart()
        {
            var necks = Canal.Necks.OrderBy(neck => neck.Along).ToList();
            for (var index = 1; index < necks.Count; index++) Assert.That(necks[index].Reach.From, Is.GreaterThan(necks[index - 1].Reach.To));
        }

        [Test]
        public void RoadBridgesCarryTheirRoads()
        {
            foreach (var site in TracedMap.Bridges(Canal).Where(site => site.CarriesARoad))
            {
                var onTheRoad = site.Road.At(site.AlongTheRoad, 0);
                var onTheCanal = Canal.GroundPointAt(new WaterPosition(site.Along, 0));
                Assert.That(onTheRoad.DistanceTo(onTheCanal), Is.LessThan(OnTheRoadMetres), site.Entry.Title);
                Assert.That(site.Road.IsCarriedAt(site.AlongTheRoad), Is.True, site.Entry.Title);
            }
        }
    }
}
