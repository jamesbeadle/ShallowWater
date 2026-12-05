using NUnit.Framework;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class LineWorkTests
    {
        private const double AMoment = 0.1;
        private const double NotStarted = 0;
        private const double Finished = 1;

        [Test]
        public void StartsWithNothingDone()
        {
            var work = LineWork.MakingFast(MooringLine.Bow);
            Assert.That(work.Share, Is.EqualTo(NotStarted));
            Assert.That(work.IsDone, Is.False);
        }

        [Test]
        public void FinishesAndGoesNoFurther()
        {
            var work = LineWork.MakingFast(MooringLine.Bow);
            work.Work(Moored.LongEnoughForAJob);
            Assert.That(work.Share, Is.EqualTo(Finished));
            Assert.That(work.IsDone, Is.True);
        }

        [Test]
        public void MakingFastHoldsLate()
        {
            var work = LineWork.MakingFast(MooringLine.Bow);
            work.Work(AMoment);
            Assert.That(work.IsLineMade, Is.False);
            work.Work(Moored.LongEnoughForAJob);
            Assert.That(work.IsLineMade, Is.True);
        }

        [Test]
        public void LettingGoHoldsAtFirst()
        {
            var work = LineWork.LettingGo(MooringLine.Bow);
            work.Work(AMoment);
            Assert.That(work.IsLettingGo, Is.True);
            Assert.That(work.IsLineMade, Is.True);
            work.Work(Moored.LongEnoughForAJob);
            Assert.That(work.IsLineMade, Is.False);
        }
    }
}
