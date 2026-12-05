using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class CartridgesTests
    {
        private const int BoxOf = 3;
        private const int OneSpent = BoxOf - 1;
        private const int MoreThanTheBox = BoxOf + 2;
        private const int Empty = 0;

        private Cartridges box;

        [SetUp]
        public void OpenAFullBox()
        {
            box = Cartridges.FullBox(RookRifle.Calibre, BoxOf);
        }

        [Test]
        public void AFullBoxIsFull()
        {
            Assert.That(box.Count, Is.EqualTo(BoxOf));
            Assert.That(box.HasAny, Is.True);
        }

        [Test]
        public void SpendingTakesOneRound()
        {
            box.Spend();
            Assert.That(box.Count, Is.EqualTo(OneSpent));
        }

        [Test]
        public void AnEmptyBoxStaysEmpty()
        {
            box.Take(BoxOf);
            box.Spend();
            Assert.That(box.Count, Is.EqualTo(Empty));
            Assert.That(box.HasAny, Is.False);
        }

        [Test]
        public void TakesOnlyWhatIsLeft()
        {
            var taken = box.Take(MoreThanTheBox);
            Assert.That(taken, Is.EqualTo(BoxOf));
            Assert.That(box.Count, Is.EqualTo(Empty));
        }
    }
}
