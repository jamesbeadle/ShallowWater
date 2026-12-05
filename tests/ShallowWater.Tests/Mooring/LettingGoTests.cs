using NUnit.Framework;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class LettingGoTests
    {
        private const double AMoment = 0.1;

        [Test]
        public void TheCentreLineGoesLast()
        {
            var mooring = Moored.Fast();
            Assert.That(mooring.CanLetGo(MooringLine.Centre), Is.False);
            Assert.That(mooring.CanLetGo(MooringLine.Bow), Is.True);
            Assert.That(mooring.CanLetGo(MooringLine.Stern), Is.True);
        }

        [Test]
        public void LettingGoTakesTime()
        {
            var mooring = Moored.Fast();
            mooring.LetGo(MooringLine.Bow);
            mooring.WorkOn(AMoment);
            Assert.That(mooring.IsBusy, Is.True);
            Assert.That(mooring.IsLaid(MooringLine.Bow), Is.True);
            Assert.That(mooring.IsMade(MooringLine.Bow), Is.False);
        }

        [Test]
        public void LettingGoUnlaysTheLine()
        {
            var mooring = Moored.Fast();
            Moored.LetGo(mooring, MooringLine.Bow);
            Assert.That(mooring.IsLaid(MooringLine.Bow), Is.False);
            Assert.That(mooring.IsFast, Is.False);
            Assert.That(mooring.CanMakeFast(MooringLine.Bow), Is.True);
        }

        [Test]
        public void LooseEndsFreeTheCentre()
        {
            var mooring = Moored.Fast();
            Moored.LetGo(mooring, MooringLine.Bow);
            Moored.LetGo(mooring, MooringLine.Stern);
            Assert.That(mooring.AreTheEndsLoose, Is.True);
            Assert.That(mooring.CanLetGo(MooringLine.Centre), Is.True);
        }

        [Test]
        public void CastingOffReturnsTheLine()
        {
            var mooring = Moored.ByTheCentreLine();
            Moored.LetGo(mooring, MooringLine.Centre);
            Assert.That(mooring.IsLineInHand, Is.True);
            Assert.That(mooring.LinesLaid, Is.Empty);
        }

        [Test]
        public void OnlyMadeLinesGo()
        {
            var mooring = Moored.ByTheCentreLine();
            Assert.That(mooring.CanLetGo(MooringLine.Bow), Is.False);
        }

        [Test]
        public void APostedLineStaysAshore()
        {
            var mooring = Moored.ByTheCentreLine();
            mooring.TakeAboard();
            mooring.TakeAshore(Moored.Towpath);
            Assert.That(mooring.IsCentreLineOnThePost, Is.True);
        }
    }
}
