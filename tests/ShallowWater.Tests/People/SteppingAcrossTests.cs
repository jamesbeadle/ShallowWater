using System;
using NUnit.Framework;
using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class SteppingAcrossTests
    {
        private const double HatchFloorMetres = 0.85;
        private const double BankTopMetres = 0.35;
        private const double GapMetres = 2.4;
        private const double BoatHeadingNorth = 0;
        private const double FacingEast = Math.PI / 2;
        private const double Leaving = 0;
        private const double Halfway = 0.5;
        private const double Arrived = 1;
        private const double NearEnough = 0.000001;
        private static readonly WorldPoint Helm = new WorldPoint(0, HatchFloorMetres, 0);
        private static readonly WorldPoint Bank = new WorldPoint(GapMetres, BankTopMetres, 0);

        [Test]
        public void GoesFromHelmToBank()
        {
            var step = SteppingAcross.Ashore(Helm, Bank, BoatHeadingNorth);
            Assert.That(Offset.Between(step.PlaceAt(Leaving), Helm).Length, Is.LessThan(NearEnough));
            Assert.That(Offset.Between(step.PlaceAt(Arrived), Bank).Length, Is.LessThan(NearEnough));
        }

        [Test]
        public void LiftsOverTheGunwale()
        {
            var step = SteppingAcross.Aboard(Bank, Helm, FacingEast, BoatHeadingNorth);
            var straight = (HatchFloorMetres + BankTopMetres) * Halfway;
            Assert.That(step.PlaceAt(Halfway).Height, Is.GreaterThan(straight));
        }

        [Test]
        public void LandsFacingTheBank()
        {
            var step = SteppingAcross.Ashore(Helm, Bank, BoatHeadingNorth);
            Assert.That(step.BearingAt(Leaving), Is.EqualTo(BoatHeadingNorth).Within(NearEnough));
            Assert.That(step.BearingAt(Arrived), Is.EqualTo(FacingEast).Within(NearEnough));
        }

        [Test]
        public void TurnsToHerHeadingAboard()
        {
            var step = SteppingAcross.Aboard(Bank, Helm, -FacingEast, BoatHeadingNorth);
            Assert.That(step.BearingAt(Halfway), Is.EqualTo(-FacingEast).Within(NearEnough));
            Assert.That(step.BearingAt(Arrived), Is.EqualTo(BoatHeadingNorth).Within(NearEnough));
        }

        [Test]
        public void AWiderGapTakesLonger()
        {
            Assert.That(SteppingAcross.SecondsOver(GapMetres * 2), Is.GreaterThan(SteppingAcross.SecondsOver(GapMetres)));
        }

        [Test]
        public void StandsAtEitherEnd()
        {
            var step = SteppingAcross.Ashore(Helm, Bank, BoatHeadingNorth);
            var standing = Stance.At(Leaving);
            Assert.That(step.PoseAt(Leaving, Leaving).LargestAngleDifferenceFrom(standing), Is.LessThan(NearEnough));
            Assert.That(step.PoseAt(Halfway, Leaving).LargestAngleDifferenceFrom(standing), Is.GreaterThan(NearEnough));
        }
    }
}
