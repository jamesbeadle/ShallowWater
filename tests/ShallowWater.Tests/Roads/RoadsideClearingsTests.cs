using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Roads;

namespace ShallowWater.Tests
{
    public sealed class RoadsideClearingsTests
    {
        private const int FirstRoad = 0;

        [Test]
        public void HedgeOpensAtADrive()
        {
            var lane = new Road(new GroundLine(new[] { new GroundPoint(0, 0), new GroundPoint(200, 0) }), RoadClasses.Lane, FirstRoad);
            var clearings = new RoadsideClearings();
            clearings.ClearAroundADrive(new GroundLine(new[] { new GroundPoint(100, 30), new GroundPoint(100, 2) }));
            Assert.That(clearings.IsCleared(new GroundPoint(101, 4), lane), Is.True);
            Assert.That(clearings.IsCleared(new GroundPoint(150, 4), lane), Is.False);
        }
    }
}
