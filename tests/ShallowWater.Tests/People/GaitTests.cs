using NUnit.Framework;
using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class GaitTests
    {
        private const double MidStride = 0.3;
        private const double Now = 0.325;
        private const double RunMetresPerSecond = WalkingPace.RunMetresPerSecond;
        private const double TurningRightRadiansPerSecond = 2;
        private const double CheckingMetresPerSecondSquared = -8;
        private const double ClimbingGrade = 0.3;
        private const double Blown = 1;
        private const double None = 0;
        private static readonly Travel Running = Travel.OnTheLevel(RunMetresPerSecond);

        [Test]
        public void LeansIntoTheTurn()
        {
            var turning = new Travel(RunMetresPerSecond, TurningRightRadiansPerSecond, None, None, None);
            Assert.That(HeadOf(turning).East, Is.GreaterThan(HeadOf(Running).East));
        }

        [Test]
        public void LeansBackToCheck()
        {
            var checking = new Travel(RunMetresPerSecond, None, CheckingMetresPerSecondSquared, None, None);
            Assert.That(HeadOf(checking).North, Is.LessThan(HeadOf(Running).North));
        }

        [Test]
        public void LeansIntoAClimb()
        {
            var climbing = new Travel(RunMetresPerSecond, None, None, ClimbingGrade, None);
            Assert.That(HeadOf(climbing).North, Is.GreaterThan(HeadOf(Running).North));
        }

        [Test]
        public void HeavesWhenBlown()
        {
            var blown = new Travel(None, None, None, None, Blown);
            var fresh = Travel.OnTheLevel(None);
            var heaving = Gait.At(MidStride, blown, Now).Of(FigurePart.Chest);
            var easy = Gait.At(MidStride, fresh, Now).Of(FigurePart.Chest);
            Assert.That(heaving.SwingRadians, Is.GreaterThan(easy.SwingRadians));
        }

        [Test]
        public void RaisesTheLeadingFootUphill()
        {
            var ahead = FootStep.Flat(None, MidStride, None);
            var uphill = ahead.OnSlope(ClimbingGrade);
            var onTheLevel = ahead.Ankle;
            var raised = uphill.Ankle;
            Assert.That(raised.Height, Is.GreaterThan(onTheLevel.Height));
            Assert.That(uphill.ToesDownRadians, Is.LessThan(ahead.ToesDownRadians));
        }

        private static WorldPoint HeadOf(Travel travel)
        {
            var frames = FigurePlacement.Of(Gait.At(MidStride, travel, Now));
            return frames[FigurePart.Head].Origin;
        }
    }
}
