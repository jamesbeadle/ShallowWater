using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class HandOnTheLineTests
    {
        private const double StepMetres = 1.5;
        private const double HalfASecond = 0.5;
        private const double NoTime = 0;
        private const double Still = 0;
        private const double Tolerance = 1e-9;

        private static readonly GroundPoint Start = new GroundPoint(0, 0);
        private static readonly GroundPoint AStepNorth = new GroundPoint(0, StepMetres);

        private HandOnTheLine hand;

        private GroundPoint Pace => hand.Velocity;

        [SetUp]
        public void TakeTheLine()
        {
            hand = new HandOnTheLine();
            hand.Rest(Start);
        }

        [Test]
        public void MovesAtTheWalkersPace()
        {
            hand.MoveTo(AStepNorth, HalfASecond);
            Assert.That(Pace.North, Is.EqualTo(StepMetres / HalfASecond).Within(Tolerance));
            Assert.That(hand.Place.IsSamePlaceAs(AStepNorth), Is.True);
        }

        [Test]
        public void AnInstantKeepsItsPace()
        {
            hand.MoveTo(AStepNorth, HalfASecond);
            hand.MoveTo(Start, NoTime);
            Assert.That(Pace.North, Is.EqualTo(StepMetres / HalfASecond).Within(Tolerance));
        }

        [Test]
        public void RestingStillsIt()
        {
            hand.MoveTo(AStepNorth, HalfASecond);
            hand.Rest(AStepNorth);
            Assert.That(Pace.Length, Is.EqualTo(Still));
        }

        [Test]
        public void LaysDownAndTakesUp()
        {
            hand.LayDown(AStepNorth);
            Assert.That(hand.IsLaidDown, Is.True);
            hand.TakeUp();
            Assert.That(hand.IsLaidDown, Is.False);
        }
    }
}
