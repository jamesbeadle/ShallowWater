using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;

namespace ShallowWater.Tests
{
    public sealed class FarmhouseTests
    {
        private const int DoorAndFiveSashes = 6;
        private const int DoorAndNineSashes = 10;
        private const int ThreeDormers = 3;
        private const double Tolerance = 1e-9;
        private static readonly GroundPoint Corner = new GroundPoint(0, 0);
        private static readonly GroundPoint HeadingEast = new GroundPoint(1, 0);

        [TestCase(FarmhouseKind.BrickGabled, DoorAndFiveSashes)]
        [TestCase(FarmhouseKind.FiveBayWithAttic, DoorAndNineSashes)]
        public void FrontFillsItsBays(FarmhouseKind kind, int pieces)
        {
            var run = Farmhouse.Of(kind).StandingAt(Corner, HeadingEast);
            var style = run.Style;
            Assert.That(style.FrontOf(run.Houses.Single(), run.EavesAboveTheGroundMetres).Count, Is.EqualTo(pieces));
        }

        [Test]
        public void DoorStandsMidway()
        {
            var run = Farmhouse.Of(FarmhouseKind.LimewashedHipped).StandingAt(Corner, HeadingEast);
            var style = run.Style;
            var door = style.FrontOf(run.Houses.Single(), run.EavesAboveTheGroundMetres).Single(piece => piece.IsDoor);
            var doorway = door.Opening;
            Assert.That(doorway.CentreAlong, Is.EqualTo(run.LengthMetres / 2).Within(Tolerance));
        }

        [Test]
        public void GrandHouseAloneHasDormers()
        {
            var grand = Farmhouse.Of(FarmhouseKind.FiveBayWithAttic).StandingAt(Corner, HeadingEast);
            var plain = Farmhouse.Of(FarmhouseKind.BrickHipped).StandingAt(Corner, HeadingEast);
            Assert.That(grand.Style.DormersOf(grand.Houses.Single(), grand.EavesAboveTheGroundMetres).Count, Is.EqualTo(ThreeDormers));
            Assert.That(plain.Style.DormersOf(plain.Houses.Single(), plain.EavesAboveTheGroundMetres), Is.Empty);
        }

        [Test]
        public void RecordedHousesAreHipped()
        {
            var tamhorn = Farmhouse.Of(FarmhouseKind.FiveBayWithAttic).StandingAt(Corner, HeadingEast);
            var bonehill = Farmhouse.Of(FarmhouseKind.LimewashedHipped).StandingAt(Corner, HeadingEast);
            Assert.That(tamhorn.IsHipped && bonehill.IsHipped, Is.True);
        }
    }
}
