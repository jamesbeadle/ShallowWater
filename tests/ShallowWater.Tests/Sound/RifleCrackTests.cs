using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Sound;

namespace ShallowWater.Tests
{
    public sealed class RifleCrackTests
    {
        private const int SamplesPerSecond = 22050;
        private const float FullScale = 1f;

        private static float[] ReportOf(Rifle rifle)
        {
            var round = rifle.Round;
            return RifleCrack.Samples(round.MuzzleEnergyJoules, SamplesPerSecond);
        }

        [Test]
        public void TheHeavierRoundIsLouder()
        {
            var rook = ReportOf(new RookRifle()).Max(sample => System.Math.Abs(sample));
            var rimfire = ReportOf(new SportingRifle()).Max(sample => System.Math.Abs(sample));
            Assert.That(rook, Is.GreaterThan(rimfire));
        }

        [Test]
        public void NeverClips()
        {
            Assert.That(ReportOf(new RookRifle()).All(sample => System.Math.Abs(sample) <= FullScale), Is.True);
        }

        [Test]
        public void TheActionIsQuieter()
        {
            var shot = ReportOf(new SportingRifle()).Max(sample => System.Math.Abs(sample));
            var sounds = new[] { RifleAction.Opening(SamplesPerSecond), RifleAction.Closing(SamplesPerSecond), RifleAction.DryFire(SamplesPerSecond), BulletStrike.Samples(SamplesPerSecond) };
            foreach (var sound in sounds) Assert.That(sound.Max(sample => System.Math.Abs(sample)), Is.GreaterThan(0).And.LessThan(shot));
        }
    }
}
