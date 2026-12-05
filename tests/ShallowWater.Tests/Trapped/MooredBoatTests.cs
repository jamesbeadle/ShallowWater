using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Trapped;

namespace ShallowWater.Tests
{
    public sealed class MooredBoatTests
    {
        private const double LongEnoughToPass = 200;
        private const double BeforeSheIsNear = 5;
        private const double Unmoved = 0;
        private const double BackOnHerBerthMetres = 0.01;
        private const double Tolerance = 1e-9;

        private MooredBoat moored;

        [SetUp]
        public void MoorHer()
        {
            moored = Trapped.BesideHerCourse();
        }

        [Test]
        public void RangesAsSheIsPassed()
        {
            var farthest = Trapped.FarthestRangedBy(moored, ThrottleNotch.FullAhead, LongEnoughToPass);
            Assert.That(farthest, Is.GreaterThan(BackOnHerBerthMetres));
        }

        [Test]
        public void RangesFurtherPassedFaster()
        {
            var passedSlowly = Trapped.FarthestRangedBy(moored, ThrottleNotch.DeadSlow, LongEnoughToPass);
            var passedFast = Trapped.FarthestRangedBy(Trapped.BesideHerCourse(), ThrottleNotch.FullAhead, LongEnoughToPass);
            Assert.That(passedFast, Is.GreaterThan(passedSlowly));
        }

        [Test]
        public void ComesUpOnHerLines()
        {
            var farthest = Trapped.FarthestRangedBy(moored, ThrottleNotch.FullAhead, LongEnoughToPass);
            Assert.That(farthest, Is.LessThanOrEqualTo(Trapped.SlackMetres + Tolerance));
        }

        [Test]
        public void SettlesAfterTheWash()
        {
            Trapped.FarthestRangedBy(moored, ThrottleNotch.FullAhead, LongEnoughToPass);
            var hull = moored.Hull;
            Assert.That(moored.IsStirring, Is.False);
            Assert.That(hull.Position.DistanceTo(Trapped.Place), Is.LessThan(BackOnHerBerthMetres));
        }

        [Test]
        public void LiesStillWithNobodyNear()
        {
            var farthest = Trapped.FarthestRangedBy(moored, ThrottleNotch.FullAhead, BeforeSheIsNear);
            Assert.That(farthest, Is.EqualTo(Unmoved));
            Assert.That(moored.IsStirring, Is.False);
        }
    }
}
