using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class BreathTests
    {
        private const double AMoment = 0.1;
        private const double TooLongToHold = 60;
        private const double LongEnoughToRecover = 60;

        private Breath breath;

        [SetUp]
        public void Breathe()
        {
            breath = new Breath();
            breath.Work(AMoment, isWantedHeld: false);
        }

        [Test]
        public void BreathingMovesTheChest()
        {
            var before = breath.RiseShare;
            breath.Work(AMoment, isWantedHeld: false);
            Assert.That(breath.RiseShare, Is.Not.EqualTo(before));
        }

        [Test]
        public void AHeldBreathStillsIt()
        {
            breath.Work(AMoment, isWantedHeld: true);
            var held = breath.RiseShare;
            breath.Work(AMoment, isWantedHeld: true);
            Assert.That(breath.IsHeld, Is.True);
            Assert.That(breath.RiseShare, Is.EqualTo(held));
        }

        [Test]
        public void HoldingTooLongStrains()
        {
            Assert.That(breath.StrainShare, Is.Zero);
            breath.Work(TooLongToHold, isWantedHeld: true);
            Assert.That(breath.StrainShare, Is.GreaterThan(0));
        }

        [Test]
        public void ASpentBreathIsCaught()
        {
            breath.Work(TooLongToHold, isWantedHeld: true);
            breath.Work(AMoment, isWantedHeld: true);
            Assert.That(breath.IsHeld, Is.False);
            breath.Work(LongEnoughToRecover, isWantedHeld: false);
            breath.Work(AMoment, isWantedHeld: true);
            Assert.That(breath.IsHeld, Is.True);
        }

        [Test]
        public void HeavesWhileCatchingIt()
        {
            breath.Work(TooLongToHold, isWantedHeld: true);
            Assert.That(breath.HeavingShare, Is.GreaterThan(0));
            breath.Work(LongEnoughToRecover, isWantedHeld: false);
            Assert.That(breath.HeavingShare, Is.Zero);
        }
    }
}
