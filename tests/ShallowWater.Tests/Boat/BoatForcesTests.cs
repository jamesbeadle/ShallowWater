using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class BoatForcesTests
    {
        private const double Ahead = 3;
        private const double ToStarboard = 5;
        private const double Swinging = 7;
        private const double AheadMetres = 4;
        private const double None = 0;

        [Test]
        public void ForcesAddPartByPart()
        {
            var one = new BoatForces(Ahead, ToStarboard, Swinging);
            var sum = one + one;
            Assert.That(sum.Ahead, Is.EqualTo(Ahead + Ahead));
            Assert.That(sum.ToStarboard, Is.EqualTo(ToStarboard + ToStarboard));
            Assert.That(sum.Swinging, Is.EqualTo(Swinging + Swinging));
        }

        [Test]
        public void APushForwardSwingsHer()
        {
            var push = BoatForces.Aside(AheadMetres, ToStarboard);
            Assert.That(push.Ahead, Is.EqualTo(None));
            Assert.That(push.ToStarboard, Is.EqualTo(ToStarboard));
            Assert.That(push.Swinging, Is.EqualTo(AheadMetres * ToStarboard));
        }

        [Test]
        public void SwayFollowsTheSwing()
        {
            var way = new BoatWay(Ahead, ToStarboard, Swinging);
            Assert.That(way.AsideAt(AheadMetres), Is.EqualTo(ToStarboard + AheadMetres * Swinging));
            Assert.That(way.AsideAt(None), Is.EqualTo(ToStarboard));
        }
    }
}
