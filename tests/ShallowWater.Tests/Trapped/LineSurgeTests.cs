using System;
using NUnit.Framework;
using ShallowWater.Game.Trapped;

namespace ShallowWater.Tests
{
    public sealed class LineSurgeTests
    {
        private const double WalkingPace = 1.5;
        private const double Twice = 2;
        private const double FourTimes = 4;
        private const double JustAhead = 10;
        private const double JustAstern = -10;
        private const double FarAhead = 55;
        private const double CloseAlongside = 1;
        private const double AcrossTheCut = 6;
        private const double LyingStill = 0;
        private const double NoPull = 0;
        private const double Tolerance = 1e-9;

        [Test]
        public void RisesWithSpeedSquared()
        {
            var slow = LineSurge.PullAt(WalkingPace, JustAhead, CloseAlongside);
            var fast = LineSurge.PullAt(WalkingPace * Twice, JustAhead, CloseAlongside);
            Assert.That(fast, Is.EqualTo(slow * FourTimes).Within(Tolerance));
        }

        [Test]
        public void FallsWithWaterBetween()
        {
            var close = LineSurge.PullAt(WalkingPace, JustAhead, CloseAlongside);
            var wide = LineSurge.PullAt(WalkingPace, JustAhead, AcrossTheCut);
            Assert.That(Math.Abs(wide), Is.LessThan(Math.Abs(close)));
        }

        [Test]
        public void FallsAwayFarAhead()
        {
            var near = LineSurge.PullAt(WalkingPace, JustAhead, CloseAlongside);
            var far = LineSurge.PullAt(WalkingPace, FarAhead, CloseAlongside);
            Assert.That(Math.Abs(far), Is.LessThan(Math.Abs(near)));
        }

        [Test]
        public void DrawsHerBackThenOn()
        {
            Assert.That(LineSurge.PullAt(WalkingPace, JustAhead, CloseAlongside), Is.LessThan(NoPull));
            Assert.That(LineSurge.PullAt(WalkingPace, JustAstern, CloseAlongside), Is.GreaterThan(NoPull));
        }

        [Test]
        public void AStillBoatPullsNothing()
        {
            Assert.That(LineSurge.PullAt(LyingStill, JustAhead, CloseAlongside), Is.EqualTo(NoPull));
        }
    }
}
