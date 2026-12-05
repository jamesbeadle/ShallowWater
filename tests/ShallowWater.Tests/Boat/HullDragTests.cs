using NUnit.Framework;
using ShallowWater.Game.Boat;

namespace ShallowWater.Tests
{
    public sealed class HullDragTests
    {
        private const double Stopped = 0;
        private const double WalkingPace = 1.5;
        private const double Brisk = 3;

        [Test]
        public void AStoppedBoatHasNone()
        {
            Assert.That(HullDrag.At(Stopped), Is.EqualTo(Stopped));
        }

        [Test]
        public void HoldsHerBackAhead()
        {
            Assert.That(HullDrag.At(WalkingPace), Is.GreaterThan(Stopped));
        }

        [Test]
        public void HoldsHerBackAstern()
        {
            Assert.That(HullDrag.At(-WalkingPace), Is.LessThan(Stopped));
        }

        [Test]
        public void GrowsWithSpeed()
        {
            Assert.That(HullDrag.At(Brisk), Is.GreaterThan(HullDrag.At(WalkingPace)));
        }

        [Test]
        public void IsHeavierSternFirst()
        {
            Assert.That(-HullDrag.At(-WalkingPace), Is.GreaterThan(HullDrag.At(WalkingPace)));
        }

        [Test]
        public void PilesUpInTheChannel()
        {
            var beyondAnyNotch = BoatHandling.TopSpeedMetresPerSecond * 2;
            Assert.That(HullDrag.At(beyondAnyNotch), Is.GreaterThan(Propeller.FullThrustNewtons));
        }
    }
}
