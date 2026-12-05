using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class TillerTests
    {
        private const double HardOver = 1;
        private const double Amidships = 0;
        private const double AMoment = 0.1;
        private const double LongEnoughToSwing = 5;
        private const double Tolerance = 1e-9;

        private Tiller tiller;

        [SetUp]
        public void TakeTheTiller()
        {
            tiller = new Tiller();
        }

        [Test]
        public void StartsAmidships()
        {
            Assert.That(tiller.Rudder, Is.EqualTo(Amidships));
        }

        [Test]
        public void SwingsAtAnArmsPace()
        {
            tiller.Put(AMoment, HardOver);
            Assert.That(tiller.Rudder, Is.EqualTo(BoatHandling.TillerSwingPerSecond * AMoment).Within(Tolerance));
        }

        [Test]
        public void StopsWhereItIsPut()
        {
            tiller.Put(LongEnoughToSwing, HardOver);
            Assert.That(tiller.Rudder, Is.EqualTo(HardOver).Within(Tolerance));
        }

        [Test]
        public void SwingsBothWays()
        {
            tiller.Put(LongEnoughToSwing, -HardOver);
            Assert.That(tiller.Rudder, Is.EqualTo(-HardOver).Within(Tolerance));
        }

        [Test]
        public void TurnsAgainstTheRudder()
        {
            Assert.That(Tiller.TurnedRadians(HardOver), Is.EqualTo(-RudderForce.HardOverRadians).Within(Tolerance));
            Assert.That(Tiller.TurnedRadians(-HardOver), Is.EqualTo(RudderForce.HardOverRadians).Within(Tolerance));
        }
    }
}
