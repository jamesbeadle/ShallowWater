using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class ThrottleTests
    {
        private const int MoreNotchesThanThereAre = 10;

        private Throttle throttle;

        [SetUp]
        public void StandAtTheControls()
        {
            throttle = new Throttle();
        }

        [Test]
        public void StartsAtStop()
        {
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.Stop));
        }

        [Test]
        public void ForwardGoesUpANotch()
        {
            throttle.Forward();
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.DeadSlow));
        }

        [Test]
        public void BackGoesDownANotch()
        {
            throttle.Back();
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.HalfAstern));
        }

        [Test]
        public void StopsAtFullAhead()
        {
            for (var push = 0; push < MoreNotchesThanThereAre; push++) throttle.Forward();
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.FullAhead));
        }

        [Test]
        public void StopsAtFullAstern()
        {
            for (var pull = 0; pull < MoreNotchesThanThereAre; pull++) throttle.Back();
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.FullAstern));
        }

        [Test]
        public void StopReturnsToStop()
        {
            throttle.Forward();
            throttle.Forward();
            throttle.Stop();
            Assert.That(throttle.Notch, Is.EqualTo(ThrottleNotch.Stop));
        }
    }
}
