using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class RudderForceTests
    {
        private const double HardOver = 1;
        private const double Amidships = 0;
        private const double GoodFlow = 3;
        private const double StillWater = 0;
        private const double None = 0;
        private const double Tolerance = 1e-9;

        private static readonly BoatWay RunningStraight = new BoatWay(GoodFlow, None, None);

        [Test]
        public void DoesNothingInStillWater()
        {
            var force = RudderForce.On(HardOver, StillWater, RunningStraight);
            Assert.That(force.ToStarboard, Is.EqualTo(None));
            Assert.That(force.Swinging, Is.EqualTo(None));
        }

        [Test]
        public void DoesNothingAmidships()
        {
            var force = RudderForce.On(Amidships, GoodFlow, RunningStraight);
            Assert.That(force.ToStarboard, Is.EqualTo(None).Within(Tolerance));
            Assert.That(force.Swinging, Is.EqualTo(None).Within(Tolerance));
        }

        [Test]
        public void SwingsHerHeadItsWay()
        {
            var force = RudderForce.On(HardOver, GoodFlow, RunningStraight);
            Assert.That(force.Swinging, Is.GreaterThan(None));
            Assert.That(force.ToStarboard, Is.LessThan(None));
        }

        [Test]
        public void DragsWhenPutOver()
        {
            var force = RudderForce.On(HardOver, GoodFlow, RunningStraight);
            Assert.That(force.Ahead, Is.LessThan(None));
        }

        [Test]
        public void IsTheSameEitherHand()
        {
            var starboard = RudderForce.On(HardOver, GoodFlow, RunningStraight);
            var port = RudderForce.On(-HardOver, GoodFlow, RunningStraight);
            Assert.That(port.Swinging, Is.EqualTo(-starboard.Swinging).Within(Tolerance));
            Assert.That(port.Ahead, Is.EqualTo(starboard.Ahead).Within(Tolerance));
        }
    }
}
