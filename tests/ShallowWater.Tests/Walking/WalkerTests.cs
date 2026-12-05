using System;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class WalkerTests
    {
        private const double AMomentSeconds = 0.1;
        private const double SettledSeconds = 3;
        private const double LongestStopSeconds = 5;
        private const double FacingWest = -Math.PI / 2;
        private const double QuarterTurnRadians = Math.PI / 2;
        private const double Still = 0;
        private static readonly Land Ground = Towpath.BesideTheCut();

        [Test]
        public void GathersPaceOverAMoment()
        {
            var early = Striding(Towpath.BankTopEastMetres, Towpath.FacingNorth, AMomentSeconds, Towpath.North, isRunning: false);
            var settled = Striding(Towpath.BankTopEastMetres, Towpath.FacingNorth, SettledSeconds, Towpath.North, isRunning: false);
            Assert.That(early.SpeedMetresPerSecond, Is.GreaterThan(Still));
            Assert.That(early.SpeedMetresPerSecond, Is.LessThan(settled.SpeedMetresPerSecond));
        }

        [Test]
        public void RunsCarryFurther()
        {
            var walking = Striding(Towpath.BankTopEastMetres, Towpath.FacingNorth, SettledSeconds, Towpath.North, isRunning: false);
            var running = Striding(Towpath.BankTopEastMetres, Towpath.FacingNorth, SettledSeconds, Towpath.North, isRunning: true);
            Assert.That(SecondsToStop(running), Is.GreaterThan(SecondsToStop(walking)));
            Assert.That(SecondsToStop(running), Is.LessThan(LongestStopSeconds));
        }

        [Test]
        public void CurvesThroughATurn()
        {
            var runner = Striding(Towpath.MeadowEastMetres, Towpath.FacingNorth, SettledSeconds, Towpath.North, isRunning: true);
            Ticks.For(AMomentSeconds, step => runner.Stride(step, Towpath.East, true, Ground, Tether.None));
            Assert.That(runner.Velocity.Dot(Towpath.North), Is.GreaterThan(Still));
            Assert.That(runner.Velocity.Dot(Towpath.East), Is.GreaterThan(Still));
            Assert.That(runner.Bearing, Is.GreaterThan(Towpath.FacingNorth).And.LessThan(QuarterTurnRadians));
        }

        [Test]
        public void ClimbsABankSlowly()
        {
            var climbing = Striding(Towpath.FootOfTheBankEastMetres, FacingWest, AMomentSeconds * 3, Towpath.West, isRunning: false);
            var onTheLevel = Striding(Towpath.MeadowEastMetres, FacingWest, AMomentSeconds * 3, Towpath.West, isRunning: false);
            Assert.That(climbing.Grade, Is.GreaterThan(Still));
            Assert.That(climbing.SpeedMetresPerSecond, Is.LessThan(onTheLevel.SpeedMetresPerSecond));
        }

        [Test]
        public void LeansBackToStop()
        {
            var runner = Striding(Towpath.MeadowEastMetres, Towpath.FacingNorth, SettledSeconds, Towpath.North, isRunning: true);
            Ticks.For(AMomentSeconds, step => runner.Stride(step, Towpath.NoWish, false, Ground, Tether.None));
            Assert.That(runner.SurgeMetresPerSecondSquared, Is.LessThan(Still));
        }

        [Test]
        public void StaysOutOfTheCut()
        {
            var walker = Striding(Towpath.BankTopEastMetres, FacingWest, SettledSeconds * 4, Towpath.West, isRunning: true);
            var place = walker.Position;
            Assert.That(place.East, Is.GreaterThan(Still));
            Assert.That(Ground.IsOpen(place), Is.True);
        }

        private static Walker Striding(double eastMetres, double bearing, double seconds, GroundPoint wish, bool isRunning)
        {
            var walker = Towpath.WalkerAt(eastMetres, bearing);
            Ticks.For(seconds, step => walker.Stride(step, wish, isRunning, Ground, Tether.None));
            return walker;
        }

        private static double SecondsToStop(Walker walker)
        {
            var seconds = Still;
            while (walker.SpeedMetresPerSecond > WalkingPace.StandingStillMetresPerSecond && seconds < LongestStopSeconds)
            {
                walker.Stride(Ticks.StepSeconds, Towpath.NoWish, false, Ground, Tether.None);
                seconds += Ticks.StepSeconds;
            }
            return seconds;
        }
    }
}
