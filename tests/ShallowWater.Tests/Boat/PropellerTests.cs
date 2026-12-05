using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class PropellerTests
    {
        private const double FullTurns = 1;
        private const double NoTurns = 0;
        private const double Stopped = 0;
        private const double UnderWay = 2;
        private const double Tolerance = 1e-9;

        [Test]
        public void GivesFullThrustFromRest()
        {
            Assert.That(Propeller.ThrustAt(FullTurns, Stopped), Is.EqualTo(Propeller.FullThrustNewtons).Within(Tolerance));
        }

        [Test]
        public void GivesNothingOutOfGear()
        {
            Assert.That(Propeller.ThrustAt(NoTurns, UnderWay), Is.EqualTo(Stopped));
        }

        [Test]
        public void BitesLessUnderWay()
        {
            Assert.That(Propeller.ThrustAt(FullTurns, UnderWay), Is.LessThan(Propeller.ThrustAt(FullTurns, Stopped)));
        }

        [Test]
        public void IsWeakerAstern()
        {
            var astern = Propeller.ThrustAt(-FullTurns, Stopped);
            Assert.That(astern, Is.LessThan(Stopped));
            Assert.That(-astern, Is.LessThan(Propeller.FullThrustNewtons));
        }

        [Test]
        public void WashesTheRudderFromRest()
        {
            Assert.That(Propeller.FlowPastTheRudder(Propeller.FullThrustNewtons, Stopped), Is.GreaterThan(Stopped));
        }

        [Test]
        public void LeavesTheRudderSlackAstern()
        {
            Assert.That(Propeller.FlowPastTheRudder(-Propeller.FullThrustNewtons, Stopped), Is.EqualTo(Stopped));
        }

        [Test]
        public void NoThrustLeavesStillWater()
        {
            Assert.That(Propeller.FlowPastTheRudder(Stopped, Stopped), Is.EqualTo(Stopped));
        }

        [Test]
        public void WalksTheSternHardestAstern()
        {
            var ahead = Propeller.Walk(Propeller.FullThrustNewtons, Stopped);
            var astern = Propeller.Walk(-Propeller.FullThrustNewtons, Stopped);
            Assert.That(-astern.ToStarboard, Is.GreaterThan(ahead.ToStarboard));
            Assert.That(astern.Swinging, Is.EqualTo(Propeller.AheadMetres * astern.ToStarboard).Within(Tolerance));
        }

        [Test]
        public void WalksLessUnderWay()
        {
            var fromRest = Propeller.Walk(Propeller.FullThrustNewtons, Stopped);
            var underWay = Propeller.Walk(Propeller.FullThrustNewtons, UnderWay);
            Assert.That(underWay.ToStarboard, Is.LessThan(fromRest.ToStarboard));
        }
    }
}
