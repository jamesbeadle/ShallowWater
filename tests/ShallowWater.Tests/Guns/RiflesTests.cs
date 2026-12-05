using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class RiflesTests
    {
        private const double LongEnoughToReload = 10;

        private Rifles rifles;

        [SetUp]
        public void PackTheRifles()
        {
            rifles = new Rifles();
        }

        [Test]
        public void StartsWithTheRookRifle()
        {
            Assert.That(rifles.InHand, Is.InstanceOf<RookRifle>());
            Assert.That(rifles.Slung, Is.InstanceOf<SportingRifle>());
        }

        [Test]
        public void ChangingSwapsThem()
        {
            var first = rifles.InHand;
            rifles.Change();
            Assert.That(rifles.InHand, Is.InstanceOf<SportingRifle>());
            Assert.That(rifles.Slung, Is.SameAs(first));
        }

        [Test]
        public void ChangingTwiceComesBack()
        {
            var first = rifles.InHand;
            rifles.Change();
            rifles.Change();
            Assert.That(rifles.InHand, Is.SameAs(first));
        }

        [Test]
        public void WorksOnlyTheRifleHeld()
        {
            var fired = rifles.InHand;
            fired.Fire();
            rifles.Change();
            rifles.Work(LongEnoughToReload);
            Assert.That(fired.IsLoaded, Is.False);
            rifles.Change();
            rifles.Work(LongEnoughToReload);
            Assert.That(fired.IsLoaded, Is.True);
        }

        [Test]
        public void OnlyOneHasATelescope()
        {
            var inHand = rifles.InHand;
            var slung = rifles.Slung;
            Assert.That(inHand.HasATelescope, Is.False);
            Assert.That(slung.HasATelescope, Is.True);
        }
    }
}
