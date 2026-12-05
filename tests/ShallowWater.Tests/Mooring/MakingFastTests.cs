using NUnit.Framework;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class MakingFastTests
    {
        private const double AMoment = 0.1;

        [Test]
        public void StartsOnTheRoof()
        {
            var mooring = new Mooring();
            Assert.That(mooring.Hold, Is.EqualTo(CentreLineHold.OnTheRoof));
            Assert.That(mooring.CanMakeFast(MooringLine.Centre), Is.False);
        }

        [Test]
        public void TakenAshoreIsInHand()
        {
            var mooring = Moored.WithTheLineInHand();
            Assert.That(mooring.IsLineInHand, Is.True);
            Assert.That(mooring.CanMakeFast(MooringLine.Centre), Is.True);
        }

        [Test]
        public void GoesBackAboard()
        {
            var mooring = Moored.WithTheLineInHand();
            mooring.TakeAboard();
            Assert.That(mooring.Hold, Is.EqualTo(CentreLineHold.OnTheRoof));
        }

        [Test]
        public void TheEndsWaitTheirTurn()
        {
            var mooring = Moored.WithTheLineInHand();
            Assert.That(mooring.CanMakeFast(MooringLine.Bow), Is.False);
            Assert.That(mooring.CanMakeFast(MooringLine.Stern), Is.False);
        }

        [Test]
        public void MakingFastTakesTime()
        {
            var mooring = Moored.WithTheLineInHand();
            mooring.MakeFast(MooringLine.Centre, Posts.LineTo(Moored.Towpath, Moored.LineMetres));
            mooring.WorkOn(AMoment);
            Assert.That(mooring.IsBusy, Is.True);
            Assert.That(mooring.IsMade(MooringLine.Centre), Is.False);
            Assert.That(mooring.IsCentreLineOnThePost, Is.False);
        }

        [Test]
        public void OneJobAtATime()
        {
            var mooring = Moored.ByTheCentreLine();
            mooring.MakeFast(MooringLine.Bow, Posts.LineTo(Moored.Towpath, Moored.LineMetres));
            Assert.That(mooring.CanMakeFast(MooringLine.Stern), Is.False);
            Assert.That(mooring.CanLetGo(MooringLine.Centre), Is.False);
        }

        [Test]
        public void FinishesOnThePost()
        {
            var mooring = Moored.ByTheCentreLine();
            Assert.That(mooring.IsBusy, Is.False);
            Assert.That(mooring.IsCentreLineOnThePost, Is.True);
            Assert.That(mooring.IsMade(MooringLine.Centre), Is.True);
            Assert.That(mooring.IsFast, Is.False);
        }

        [Test]
        public void ThreeLinesMakeHerFast()
        {
            var mooring = Moored.Fast();
            Assert.That(mooring.IsFast, Is.True);
            Assert.That(mooring.LinesLaid, Is.EquivalentTo(new[] { MooringLine.Centre, MooringLine.Bow, MooringLine.Stern }));
        }

        [Test]
        public void MadeLinesAreNotRemade()
        {
            var mooring = Moored.Fast();
            Assert.That(mooring.CanMakeFast(MooringLine.Bow), Is.False);
            Assert.That(mooring.CanMakeFast(MooringLine.Centre), Is.False);
        }
    }
}
