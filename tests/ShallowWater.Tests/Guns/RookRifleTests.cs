using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class RookRifleTests
    {
        private const double AMoment = 0.1;
        private const double LongEnoughToReload = 10;
        private const int OneFired = RookRifle.BoxOf - 1;
        private const int Empty = 0;

        private RookRifle rifle;
        private Cartridges box;

        [SetUp]
        public void TakeUpTheRifle()
        {
            rifle = new RookRifle();
            box = rifle.Cartridges;
        }

        [Test]
        public void ComesToHandLoaded()
        {
            Assert.That(rifle.IsLoaded, Is.True);
            Assert.That(rifle.IsEmpty, Is.False);
            Assert.That(box.Count, Is.EqualTo(RookRifle.BoxOf));
        }

        [Test]
        public void AShotSpendsOneCartridge()
        {
            rifle.Fire();
            Assert.That(box.Count, Is.EqualTo(OneFired));
        }

        [Test]
        public void NeedsReloadingAfterAShot()
        {
            rifle.Fire();
            rifle.Work(AMoment);
            Assert.That(rifle.IsLoaded, Is.False);
            rifle.Work(LongEnoughToReload);
            Assert.That(rifle.IsLoaded, Is.True);
        }

        [Test]
        public void WillNotFireWhileReloading()
        {
            rifle.Fire();
            rifle.Fire();
            Assert.That(box.Count, Is.EqualTo(OneFired));
        }

        [Test]
        public void RunsOutWithTheBox()
        {
            for (var shot = 0; shot < RookRifle.BoxOf; shot++) FireAndReload();
            Assert.That(box.Count, Is.EqualTo(Empty));
            Assert.That(rifle.IsLoaded, Is.False);
            Assert.That(rifle.IsEmpty, Is.True);
            rifle.Fire();
            Assert.That(box.Count, Is.EqualTo(Empty));
        }

        [Test]
        public void ShoulderingIsRemembered()
        {
            rifle.Shoulder(true);
            Assert.That(rifle.IsShouldered, Is.True);
            rifle.Shoulder(false);
            Assert.That(rifle.IsShouldered, Is.False);
        }

        private void FireAndReload()
        {
            rifle.Fire();
            rifle.Work(LongEnoughToReload);
        }
    }
}
