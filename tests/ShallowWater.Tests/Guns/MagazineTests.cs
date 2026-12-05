using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class MagazineTests
    {
        private const int Capacity = 5;
        private const int BoxOf = 8;
        private const int LeftInTheBox = BoxOf - Capacity;
        private const int OneFired = Capacity - 1;
        private const int Empty = 0;
        private const double BoltCycleSeconds = 0.6;
        private const double ChangeSeconds = 2.4;
        private const double HalfABoltCycle = BoltCycleSeconds / 2;
        private const double HalfAChange = ChangeSeconds / 2;

        private Cartridges box;
        private Magazine magazine;

        [SetUp]
        public void FillTheMagazine()
        {
            box = Cartridges.FullBox(SportingRifle.Calibre, BoxOf);
            magazine = new Magazine(box, Capacity, BoltCycleSeconds, ChangeSeconds);
        }

        [Test]
        public void FillsFromTheBox()
        {
            Assert.That(magazine.Rounds, Is.EqualTo(Capacity));
            Assert.That(box.Count, Is.EqualTo(LeftInTheBox));
            Assert.That(magazine.IsLoaded, Is.True);
        }

        [Test]
        public void TheBoltCyclesBetweenShots()
        {
            magazine.Fire();
            Assert.That(magazine.Rounds, Is.EqualTo(OneFired));
            magazine.Work(HalfABoltCycle);
            Assert.That(magazine.IsLoaded, Is.False);
            magazine.Work(BoltCycleSeconds);
            Assert.That(magazine.IsLoaded, Is.True);
        }

        [Test]
        public void ChangesAfterTheLastRound()
        {
            Shoot(Capacity);
            Assert.That(magazine.Rounds, Is.EqualTo(Empty));
            magazine.Work(HalfAChange);
            Assert.That(magazine.IsLoaded, Is.False);
            magazine.Work(ChangeSeconds);
            Assert.That(magazine.Rounds, Is.EqualTo(LeftInTheBox));
            Assert.That(magazine.IsLoaded, Is.True);
        }

        [Test]
        public void StaysEmptyWithTheBox()
        {
            Shoot(Capacity);
            magazine.Work(ChangeSeconds);
            Shoot(LeftInTheBox);
            magazine.Work(ChangeSeconds);
            Assert.That(magazine.Rounds, Is.EqualTo(Empty));
            Assert.That(box.Count, Is.EqualTo(Empty));
            Assert.That(magazine.IsLoaded, Is.False);
        }

        private void Shoot(int shots)
        {
            for (var shot = 0; shot < shots; shot++) CycleAndFire();
        }

        private void CycleAndFire()
        {
            magazine.Work(BoltCycleSeconds);
            magazine.Fire();
        }
    }
}
