using NUnit.Framework;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class LayingTests
    {
        private const double StepSeconds = 0.0005;
        private const double AHandsBreadthMetres = 0.02;
        private const double HalfWay = 0.5;
        private const double Twice = 2;

        private static readonly WorldPoint Eye = new WorldPoint(0, 1.5, 0);

        private static readonly Rifle[] Each = { new RookRifle(), new SportingRifle() };

        [TestCaseSource(nameof(Each))]
        public void StrikesTrueAtItsZero(Rifle rifle)
        {
            Assert.That(AboveTheSightLineAt(rifle, rifle.ZeroMetres), Is.EqualTo(0).Within(AHandsBreadthMetres));
        }

        [TestCaseSource(nameof(Each))]
        public void FliesHighInsideItsZero(Rifle rifle)
        {
            Assert.That(AboveTheSightLineAt(rifle, rifle.ZeroMetres * HalfWay), Is.GreaterThan(0));
        }

        [TestCaseSource(nameof(Each))]
        public void DropsLowBeyondItsZero(Rifle rifle)
        {
            Assert.That(AboveTheSightLineAt(rifle, rifle.ZeroMetres * Twice), Is.LessThan(-AHandsBreadthMetres));
        }

        [TestCaseSource(nameof(Each))]
        public void LeavesBelowTheSights(Rifle rifle)
        {
            var bullet = rifle.Fired(Eye, Offset.North);
            var muzzle = bullet.Position;
            Assert.That(muzzle.Height, Is.LessThan(Eye.Height));
        }

        [Test]
        public void TheTelescopeSitsHigher()
        {
            var open = new RookRifle().Sight;
            var telescope = new SportingRifle().Sight;
            Assert.That(telescope.AboveTheBoreMetres, Is.GreaterThan(open.AboveTheBoreMetres));
        }

        private static double AboveTheSightLineAt(Rifle rifle, double metres)
        {
            var bullet = rifle.Fired(Eye, Offset.North);
            var position = bullet.Position;
            while (position.North < metres)
            {
                bullet.Fly(StepSeconds);
                position = bullet.Position;
            }
            return position.Height - Eye.Height;
        }
    }
}
