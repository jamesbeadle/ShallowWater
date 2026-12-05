using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class HullCrossFlowTests
    {
        private const double None = 0;
        private const double Sideways = 0.5;
        private const double Swinging = 0.1;
        private const double Tolerance = 1e-6;

        [Test]
        public void RunningStraightFeelsNone()
        {
            var force = HullCrossFlow.On(new BoatWay(Sideways, None, None));
            Assert.That(force.ToStarboard, Is.EqualTo(None).Within(Tolerance));
            Assert.That(force.Swinging, Is.EqualTo(None).Within(Tolerance));
        }

        [Test]
        public void ResistsGoingSideways()
        {
            var force = HullCrossFlow.On(new BoatWay(None, Sideways, None));
            Assert.That(force.ToStarboard, Is.LessThan(None));
            Assert.That(force.Swinging, Is.EqualTo(None).Within(Tolerance));
        }

        [Test]
        public void ResistsSwinging()
        {
            var force = HullCrossFlow.On(new BoatWay(None, None, Swinging));
            Assert.That(force.Swinging, Is.LessThan(None));
            Assert.That(force.ToStarboard, Is.EqualTo(None).Within(Tolerance));
        }

        [Test]
        public void ResistsEitherWayAlike()
        {
            var toStarboard = HullCrossFlow.On(new BoatWay(None, Sideways, None));
            var toPort = HullCrossFlow.On(new BoatWay(None, -Sideways, None));
            Assert.That(toPort.ToStarboard, Is.EqualTo(-toStarboard.ToStarboard).Within(Tolerance));
        }
    }
}
