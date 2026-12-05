using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class ReversingPauseTests
    {
        private const double LongEnoughToSettle = 30;
        private const double PartOfThePause = BoatHandling.ReversingPauseSeconds / 2;
        private const double MostOfThePause = BoatHandling.ReversingPauseSeconds * 3 / 4;

        private Engine engine;

        [SetUp]
        public void StartTheEngine()
        {
            engine = new Engine();
        }

        [Test]
        public void StopsTheEngine()
        {
            Run(PartOfThePause, ThrottleNotch.FullAstern);
            Assert.That(engine.IsStopped, Is.True);
        }

        [Test]
        public void EndsWithTheEngineRunning()
        {
            Run(LongEnoughToSettle, ThrottleNotch.FullAstern);
            Assert.That(engine.IsStopped, Is.False);
        }

        [Test]
        public void IsNotTickover()
        {
            Run(LongEnoughToSettle, ThrottleNotch.Stop);
            Assert.That(engine.IsStopped, Is.False);
        }

        [Test]
        public void EndsWhenTheLeverReturns()
        {
            Run(PartOfThePause, ThrottleNotch.FullAstern);
            engine.Run(Ticks.StepSeconds, ThrottleNotch.FullAhead);
            Assert.That(engine.IsStopped, Is.False);
        }

        [Test]
        public void StartsAfreshEachTime()
        {
            Run(PartOfThePause, ThrottleNotch.FullAstern);
            engine.Run(Ticks.StepSeconds, ThrottleNotch.Stop);
            Run(MostOfThePause, ThrottleNotch.FullAstern);
            Assert.That(engine.IsStopped, Is.True);
        }

        private void Run(double seconds, ThrottleNotch notch)
        {
            Ticks.For(seconds, step => engine.Run(step, notch));
        }
    }
}
