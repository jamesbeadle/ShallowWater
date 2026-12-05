using System;
using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class HoldTests
    {
        private const double AFrameSeconds = 1.0 / 60;
        private const double LongEnoughToSettle = 10;
        private const double TooLongToHold = 60;
        private const int FramesWatched = 240;

        private Hold hold;

        [SetUp]
        public void Shoulder()
        {
            hold = new Hold();
            hold.Raise();
        }

        [Test]
        public void TheMuzzleNeverLiesStill()
        {
            Assert.That(WidestWanderWith(isBreathHeld: false), Is.GreaterThan(0));
        }

        [Test]
        public void SettlesAfterComingUp()
        {
            var justRaised = hold.Unsteadiness;
            hold.Work(LongEnoughToSettle, isBreathWantedHeld: false);
            Assert.That(hold.Unsteadiness, Is.LessThan(justRaised));
        }

        [Test]
        public void AHeldBreathSteadiesIt()
        {
            hold.Work(LongEnoughToSettle, isBreathWantedHeld: false);
            var breathing = WidestWanderWith(isBreathHeld: false);
            var other = new Hold();
            other.Work(LongEnoughToSettle, isBreathWantedHeld: false);
            hold = other;
            Assert.That(WidestWanderWith(isBreathHeld: true), Is.LessThan(breathing));
        }

        [Test]
        public void StrainingUnsteadiesIt()
        {
            hold.Work(LongEnoughToSettle, isBreathWantedHeld: false);
            var settled = hold.Unsteadiness;
            hold.Work(TooLongToHold, isBreathWantedHeld: true);
            Assert.That(hold.Unsteadiness, Is.GreaterThan(settled));
        }

        [Test]
        public void AShotJoltsIt()
        {
            var aim = new Aim();
            aim.Work(LongEnoughToSettle, isBreathWantedHeld: false);
            var before = aim.Wander;
            aim.Kick(new RookRifle());
            aim.Work(AFrameSeconds, isBreathWantedHeld: false);
            var after = aim.Wander;
            Assert.That(after.UpRadians, Is.GreaterThan(before.UpRadians));
        }

        private double WidestWanderWith(bool isBreathHeld)
        {
            var highest = double.MinValue;
            var lowest = double.MaxValue;
            for (var frame = 0; frame < FramesWatched; frame++)
            {
                hold.Work(AFrameSeconds, isBreathHeld);
                var wander = hold.Wander;
                highest = Math.Max(highest, wander.UpRadians);
                lowest = Math.Min(lowest, wander.UpRadians);
            }
            return highest - lowest;
        }
    }
}
