using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class EngineTests
    {
        private const double LongEnoughToSettle = 30;
        private const double Stopped = 0;
        private const double Tolerance = 1e-3;

        private Engine engine;

        [SetUp]
        public void StartTheEngine()
        {
            engine = new Engine();
        }

        [Test]
        public void IdlesAtStop()
        {
            Run(LongEnoughToSettle, ThrottleNotch.Stop);
            Assert.That(engine.Turns, Is.EqualTo(Stopped));
        }

        [TestCase(ThrottleNotch.DeadSlow)]
        [TestCase(ThrottleNotch.HalfAhead)]
        [TestCase(ThrottleNotch.FullAhead)]
        [TestCase(ThrottleNotch.HalfAstern)]
        [TestCase(ThrottleNotch.FullAstern)]
        public void SettlesAtItsNotch(ThrottleNotch notch)
        {
            Run(LongEnoughToSettle, notch);
            Assert.That(engine.Turns, Is.EqualTo(BoatHandling.TurnsAt[notch]).Within(Tolerance));
        }

        [Test]
        public void TakesTimeToAnswer()
        {
            engine.Run(Ticks.StepSeconds, ThrottleNotch.FullAhead);
            Assert.That(engine.Turns, Is.GreaterThan(Stopped));
            Assert.That(engine.Turns, Is.LessThan(BoatHandling.TurnsAt[ThrottleNotch.FullAhead]));
        }

        [Test]
        public void PausesBeforeReversing()
        {
            Run(LongEnoughToSettle, ThrottleNotch.FullAhead);
            Run(BoatHandling.ReversingPauseSeconds, ThrottleNotch.FullAstern);
            Assert.That(engine.Turns, Is.GreaterThanOrEqualTo(Stopped));
        }

        [Test]
        public void PausesFromAStandstillToo()
        {
            Run(BoatHandling.ReversingPauseSeconds / 2, ThrottleNotch.FullAstern);
            Assert.That(engine.Turns, Is.EqualTo(Stopped));
        }

        [Test]
        public void ComesBackAheadFromAstern()
        {
            Run(LongEnoughToSettle, ThrottleNotch.FullAstern);
            Run(LongEnoughToSettle, ThrottleNotch.FullAhead);
            Assert.That(engine.Turns, Is.EqualTo(BoatHandling.TurnsAt[ThrottleNotch.FullAhead]).Within(Tolerance));
        }

        private void Run(double seconds, ThrottleNotch notch)
        {
            Ticks.For(seconds, step => engine.Run(step, notch));
        }
    }
}
