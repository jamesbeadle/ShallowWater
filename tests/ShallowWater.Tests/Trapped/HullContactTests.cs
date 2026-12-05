using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Trapped;

namespace ShallowWater.Tests
{
    public sealed class HullContactTests
    {
        private const double OverlappingMetres = 1.5;
        private const double WellClearMetres = 8;
        private const double UnderWaySeconds = 20;
        private const double ASecond = 1;

        private MooredBoat moored;
        private MooredBoat[] fleet;

        [SetUp]
        public void MoorHer()
        {
            moored = Trapped.BesideHerCourse();
            fleet = new[] { moored };
        }

        [Test]
        public void KeepsHerOffMooredHulls()
        {
            var boat = Alongside(Sparrow.Lying(), OverlappingMetres);
            Ticks.For(ASecond, step => HullContact.Keep(boat, fleet));
            Assert.That(PointsOverTheMooredHull(boat), Is.Empty);
        }

        [Test]
        public void PushesHerTowardsOpenWater()
        {
            var boat = Alongside(Sparrow.Lying(), OverlappingMetres);
            var before = boat.Position;
            HullContact.Keep(boat, fleet);
            var after = boat.Position;
            Assert.That(after.East, Is.GreaterThan(before.East));
            Assert.That(after.North, Is.EqualTo(before.North));
        }

        [Test]
        public void AHitSetsHerRanging()
        {
            var boat = Alongside(Sparrow.After(UnderWaySeconds, ThrottleNotch.FullAhead, Sparrow.RudderAmidships), OverlappingMetres);
            HullContact.Keep(boat, fleet);
            Assert.That(moored.IsStirring, Is.True);
        }

        [Test]
        public void IgnoresHerInOpenWater()
        {
            var boat = Alongside(Sparrow.Lying(), WellClearMetres);
            var before = boat.Position;
            HullContact.Keep(boat, fleet);
            Assert.That(boat.Position.IsSamePlaceAs(before), Is.True);
            Assert.That(moored.IsStirring, Is.False);
        }

        private static BoatMotion Alongside(BoatMotion boat, double abeamMetres)
        {
            var berth = Trapped.Place + new GroundPoint(abeamMetres, 0);
            boat.Shift(berth - boat.Position);
            return boat;
        }

        private HullPoint[] PointsOverTheMooredHull(BoatMotion boat)
        {
            var onTheMooredHull = HullOutline.Points.Select(point => HullPoint.On(moored.Hull, boat.PointOf(point)));
            return onTheMooredHull.Where(HullPlan.IsOver).ToArray();
        }
    }
}
