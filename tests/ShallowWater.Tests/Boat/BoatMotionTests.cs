using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class BoatMotionTests
    {
        private const double HardOver = 1;
        private const double AWhile = 20;
        private const double LongEnoughToSettle = 240;
        private const double Stopped = 0;
        private const double Tolerance = 1e-9;

        [Test]
        public void LiesStillWhenStopped()
        {
            var boat = Sparrow.After(AWhile, ThrottleNotch.Stop, Sparrow.RudderAmidships);
            Assert.That(boat.Position.IsSamePlaceAs(Sparrow.Berth), Is.True);
            Assert.That(boat.Bearing, Is.EqualTo(Sparrow.HeadingNorth));
        }

        [Test]
        public void GathersWayAhead()
        {
            var boat = Sparrow.After(AWhile, ThrottleNotch.HalfAhead, Sparrow.RudderAmidships);
            var position = boat.Position;
            Assert.That(boat.SpeedMetresPerSecond, Is.GreaterThan(Stopped));
            Assert.That(position.North, Is.GreaterThan(Stopped));
        }

        [Test]
        public void GathersSternwayAstern()
        {
            var boat = Sparrow.After(AWhile, ThrottleNotch.HalfAstern, Sparrow.RudderAmidships);
            Assert.That(boat.SpeedMetresPerSecond, Is.LessThan(Stopped));
        }

        [Test]
        public void SettlesWithinHerTopSpeed()
        {
            var boat = Sparrow.After(LongEnoughToSettle, ThrottleNotch.FullAhead, Sparrow.RudderAmidships);
            Assert.That(boat.SpeedMetresPerSecond, Is.LessThanOrEqualTo(BoatHandling.TopSpeedMetresPerSecond));
            Assert.That(boat.SpeedMetresPerSecond, Is.GreaterThan(BoatHandling.TopSpeedMetresPerSecond / 2));
        }

        [Test]
        public void WillNotSteerWithoutWay()
        {
            var boat = Sparrow.After(AWhile, ThrottleNotch.Stop, HardOver);
            Assert.That(boat.Bearing, Is.EqualTo(Sparrow.HeadingNorth));
        }

        [Test]
        public void AnswersTheRudderUnderWay()
        {
            var toStarboard = Sparrow.After(AWhile, ThrottleNotch.HalfAhead, HardOver);
            var toPort = Sparrow.After(AWhile, ThrottleNotch.HalfAhead, -HardOver);
            Assert.That(toStarboard.Bearing, Is.GreaterThan(Sparrow.HeadingNorth));
            Assert.That(toPort.Bearing, Is.LessThan(Sparrow.HeadingNorth));
        }

        [Test]
        public void StopsDeadAgainstTheLine()
        {
            var boat = Sparrow.After(AWhile, ThrottleNotch.HalfAhead, Sparrow.RudderAmidships);
            boat.LieAgainstTheLine(Ticks.StepSeconds, ThrottleNotch.HalfAhead);
            Assert.That(boat.SpeedMetresPerSecond, Is.EqualTo(Stopped));
            Assert.That(boat.SwingRadiansPerSecond, Is.EqualTo(Stopped));
            Assert.That(boat.Thrust, Is.GreaterThan(Stopped));
        }

        [Test]
        public void HerBowLiesAhead()
        {
            var boat = Sparrow.Lying();
            var bow = boat.PointOf(new HullPoint(BoatSize.HalfLengthMetres, BoatSides.Amidships));
            Assert.That(bow.North, Is.EqualTo(BoatSize.HalfLengthMetres).Within(Tolerance));
            Assert.That(bow.East, Is.EqualTo(Stopped).Within(Tolerance));
        }
    }
}
