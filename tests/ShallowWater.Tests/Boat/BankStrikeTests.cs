using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;

namespace ShallowWater.Tests
{
    public sealed class BankStrikeTests
    {
        private const double PushNewtons = 4000;
        private const double PushSeconds = 3;
        private const double Stopped = 0;

        private static readonly BoatForces PushToStarboard = new BoatForces(Stopped, PushNewtons, Stopped);
        private static readonly GroundPoint East = new GroundPoint(1, 0);
        private static readonly GroundPoint West = new GroundPoint(-1, 0);
        private static readonly GroundPoint Amidships = new GroundPoint(0, 0);

        [Test]
        public void ReboundsOffTheBank()
        {
            var boat = Sparrow.Pushed(PushSeconds, PushToStarboard);
            var closing = boat.Velocity.Dot(East);
            boat.Strike(Amidships, West);
            var leaving = boat.Velocity.Dot(West);
            Assert.That(closing, Is.GreaterThan(Stopped));
            Assert.That(leaving, Is.GreaterThan(Stopped));
            Assert.That(leaving, Is.LessThan(closing));
        }

        [Test]
        public void IgnoresABoatMovingOff()
        {
            var boat = Sparrow.Pushed(PushSeconds, PushToStarboard);
            var before = boat.Velocity;
            boat.Strike(Amidships, East);
            Assert.That(boat.Velocity.IsSamePlaceAs(before), Is.True);
        }

        [Test]
        public void ABowStrikeSwingsHer()
        {
            var boat = Sparrow.Pushed(PushSeconds, PushToStarboard);
            var swingBefore = boat.SwingRadiansPerSecond;
            boat.Strike(new GroundPoint(Stopped, BoatSize.HalfLengthMetres), West);
            Assert.That(boat.SwingRadiansPerSecond, Is.LessThan(swingBefore));
        }
    }
}
