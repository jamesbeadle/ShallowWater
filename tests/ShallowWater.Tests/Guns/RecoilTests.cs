using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class RecoilTests
    {
        private const double AFrameSeconds = 1.0 / 60;
        private const double LongEnoughToSettle = 2;
        private const double Negligible = 0.00001;
        private const int FramesOfTheKick = 30;

        [Test]
        public void RestsUntilFired()
        {
            var recoil = new Recoil();
            recoil.Work(LongEnoughToSettle);
            Assert.That(recoil.RiseRadians, Is.Zero);
        }

        [Test]
        public void AShotLiftsTheMuzzle()
        {
            Assert.That(HighestRiseOf(new RookRifle()), Is.GreaterThan(0));
        }

        [Test]
        public void TheMuzzleComesBackDown()
        {
            var recoil = new Recoil();
            recoil.Kick(new RookRifle().RecoilMetresPerSecond);
            recoil.Work(LongEnoughToSettle);
            Assert.That(recoil.RiseRadians, Is.EqualTo(0).Within(Negligible));
        }

        [Test]
        public void TheHeavierRoundKicksHarder()
        {
            Assert.That(HighestRiseOf(new RookRifle()), Is.GreaterThan(HighestRiseOf(new SportingRifle())));
        }

        private static double HighestRiseOf(Rifle rifle)
        {
            var recoil = new Recoil();
            recoil.Kick(rifle.RecoilMetresPerSecond);
            var highest = 0.0;
            for (var frame = 0; frame < FramesOfTheKick; frame++)
            {
                recoil.Work(AFrameSeconds);
                highest = System.Math.Max(highest, recoil.RiseRadians);
            }
            return highest;
        }
    }
}
