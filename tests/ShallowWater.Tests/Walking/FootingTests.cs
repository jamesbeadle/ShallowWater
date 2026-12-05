using NUnit.Framework;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class FootingTests
    {
        private const double RoadMetres = 0;
        private const double KerbMetres = 0.12;
        private const double SettledSeconds = 1;
        private const double NearEnoughMetres = 0.001;

        [Test]
        public void EasesUpAStep()
        {
            var footing = new Footing();
            footing.StandOn(RoadMetres);
            footing.Settle(Ticks.StepSeconds, KerbMetres);
            Assert.That(footing.HeightMetres, Is.GreaterThan(RoadMetres).And.LessThan(KerbMetres));
        }

        [Test]
        public void SettlesOnTheGround()
        {
            var footing = new Footing();
            footing.StandOn(RoadMetres);
            Ticks.For(SettledSeconds, step => footing.Settle(step, KerbMetres));
            Assert.That(footing.HeightMetres, Is.EqualTo(KerbMetres).Within(NearEnoughMetres));
        }
    }
}
