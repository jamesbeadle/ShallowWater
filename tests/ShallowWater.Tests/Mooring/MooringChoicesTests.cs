using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class MooringChoicesTests
    {
        private const double TowpathEast = -3;
        private const double FarDownMetres = 200;

        private static readonly GroundPoint FarDownTheTowpath = new GroundPoint(TowpathEast, FarDownMetres);
        private static readonly GroundPoint BesideTheBow = new GroundPoint(TowpathEast, BoatSize.HalfLengthMetres);
        private static readonly GroundPoint BesideTheStern = new GroundPoint(TowpathEast, -BoatSize.HalfLengthMetres);

        [Test]
        public void OffersTheCentreLineFirst()
        {
            var choice = MooringChoices.ToMakeFast(Moored.WithTheLineInHand(), Sparrow.Lying(), Moored.Towpath);
            Assert.That(choice, Is.EqualTo(MooringLine.Centre));
        }

        [Test]
        public void OffersNothingAboard()
        {
            var choice = MooringChoices.ToMakeFast(new Mooring(), Sparrow.Lying(), Moored.Towpath);
            Assert.That(choice, Is.Null);
        }

        [Test]
        public void OffersTheBowLineForward()
        {
            var choice = MooringChoices.ToMakeFast(Moored.ByTheCentreLine(), Sparrow.Lying(), BesideTheBow);
            Assert.That(choice, Is.EqualTo(MooringLine.Bow));
        }

        [Test]
        public void OffersTheSternLineAft()
        {
            var choice = MooringChoices.ToMakeFast(Moored.ByTheCentreLine(), Sparrow.Lying(), BesideTheStern);
            Assert.That(choice, Is.EqualTo(MooringLine.Stern));
        }

        [Test]
        public void OffersNoEndTooFar()
        {
            var choice = MooringChoices.ToMakeFast(Moored.ByTheCentreLine(), Sparrow.Lying(), FarDownTheTowpath);
            Assert.That(choice, Is.Null);
        }

        [Test]
        public void LetsTheEndsGoFirst()
        {
            var choice = MooringChoices.ToLetGo(Moored.Fast(), Moored.Towpath);
            Assert.That(choice, Is.EqualTo(MooringLine.Bow));
        }

        [Test]
        public void CastsOffWithEndsLoose()
        {
            var choice = MooringChoices.ToLetGo(Moored.ByTheCentreLine(), Moored.Towpath);
            Assert.That(choice, Is.EqualTo(MooringLine.Centre));
        }

        [Test]
        public void LetsNothingGoFromAfar()
        {
            var choice = MooringChoices.ToLetGo(Moored.Fast(), FarDownTheTowpath);
            Assert.That(choice, Is.Null);
        }
    }
}
