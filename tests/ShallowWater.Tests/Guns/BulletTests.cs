using NUnit.Framework;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class BulletTests
    {
        private const double AFrameSeconds = 1.0 / 60;
        private const double CarryMetres = 90;

        private static readonly WorldPoint Muzzle = new WorldPoint(0, 1.5, 0);

        private RookRifle rifle;
        private Bullet bullet;

        [SetUp]
        public void FireLevel()
        {
            rifle = new RookRifle();
            bullet = new Bullet(rifle.Round, Muzzle, Offset.North, CarryMetres);
        }

        [Test]
        public void LeavesAtMuzzleVelocity()
        {
            var round = rifle.Round;
            Assert.That(bullet.MetresPerSecond, Is.EqualTo(round.MuzzleMetresPerSecond).Within(0.001));
        }

        [Test]
        public void TakesTimeToArrive()
        {
            var flight = bullet.Fly(AFrameSeconds);
            Assert.That(flight.LengthMetres, Is.GreaterThan(0).And.LessThan(CarryMetres));
            Assert.That(bullet.IsSpent, Is.False);
        }

        [Test]
        public void FallsAsItFlies()
        {
            FlyOut();
            var position = bullet.Position;
            Assert.That(position.Height, Is.LessThan(Muzzle.Height));
        }

        [Test]
        public void SlowsThroughTheAir()
        {
            var round = rifle.Round;
            FlyOut();
            Assert.That(bullet.MetresPerSecond, Is.LessThan(round.MuzzleMetresPerSecond));
        }

        [Test]
        public void EachFlightJoinsTheLast()
        {
            var first = bullet.Fly(AFrameSeconds);
            var second = bullet.Fly(AFrameSeconds);
            Assert.That(Offset.Between(first.To, second.From).Length, Is.Zero);
        }

        [Test]
        public void IsSpentAtItsCarry()
        {
            var round = rifle.Round;
            FlyOut();
            Assert.That(bullet.FlownMetres, Is.GreaterThanOrEqualTo(CarryMetres));
            Assert.That(bullet.FlownSeconds, Is.GreaterThan(CarryMetres / round.MuzzleMetresPerSecond));
        }

        private void FlyOut()
        {
            while (!bullet.IsSpent) bullet.Fly(AFrameSeconds);
        }
    }
}
