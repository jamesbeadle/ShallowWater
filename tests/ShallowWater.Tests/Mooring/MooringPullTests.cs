using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class MooringPullTests
    {
        private const double None = 0;
        private const double ShortLineMetres = 1;

        private static readonly GroundPoint BeyondTheLine = new GroundPoint(CentreLine.LengthMetres * 2, 0);
        private static readonly GroundPoint WithinTheLine = new GroundPoint(CentreLine.LengthMetres / 2, 0);

        [Test]
        public void NothingPullsAboard()
        {
            var pull = MooringPull.On(new Mooring(), Sparrow.Lying());
            Assert.That(pull.ToStarboard, Is.EqualTo(None));
        }

        [Test]
        public void ARunOutLinePulls()
        {
            var mooring = new Mooring();
            mooring.TakeAshore(BeyondTheLine);
            var pull = MooringPull.On(mooring, Sparrow.Lying());
            Assert.That(pull.ToStarboard, Is.GreaterThan(None));
        }

        [Test]
        public void ACloseHandHangsSlack()
        {
            var mooring = new Mooring();
            mooring.TakeAshore(WithinTheLine);
            var pull = MooringPull.On(mooring, Sparrow.Lying());
            Assert.That(pull.ToStarboard, Is.EqualTo(None));
        }

        [Test]
        public void LaidDownIsSlack()
        {
            var mooring = new Mooring();
            mooring.TakeAshore(BeyondTheLine);
            mooring.Hand.LayDown(BeyondTheLine);
            var pull = MooringPull.On(mooring, Sparrow.Lying());
            Assert.That(pull.ToStarboard, Is.EqualTo(None));
        }

        [Test]
        public void ALaidLineHoldsHer()
        {
            var mooring = Moored.WithTheLineInHand();
            mooring.MakeFast(MooringLine.Centre, Posts.LineTo(Moored.Towpath, ShortLineMetres));
            mooring.WorkOn(Moored.LongEnoughForAJob);
            var pull = MooringPull.On(mooring, Sparrow.Lying());
            Assert.That(pull.ToStarboard, Is.LessThan(None));
        }
    }
}
