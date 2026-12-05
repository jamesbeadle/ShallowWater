using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class DutchBarnTests
    {
        private const double Tolerance = 1e-9;
        private const int EmptyBays = 1;

        [Test]
        public void RoofCrownsOverTheMiddle()
        {
            var sheets = StraightCut.PointsOf(Homestead.DutchBarnRaised(), Surface.CorrugatedIron);
            var crown = Heights.GroundMetres + DutchBarn.EavesAboveTheGroundMetres + DutchBarnRoof.RiseMetres;
            Assert.That(sheets.Max(point => point.Height), Is.EqualTo(crown).Within(Tolerance));
        }

        [Test]
        public void RoofSpringsFromTheEaves()
        {
            var sheets = StraightCut.PointsOf(Homestead.DutchBarnRaised(), Surface.CorrugatedIron);
            var eaves = Heights.GroundMetres + DutchBarn.EavesAboveTheGroundMetres;
            Assert.That(sheets.Min(point => point.Height), Is.EqualTo(eaves).Within(Tolerance));
        }

        [Test]
        public void StanchionsStandOnTheGround()
        {
            var iron = StraightCut.PointsOf(Homestead.DutchBarnRaised(), Surface.Iron);
            Assert.That(iron.Min(point => point.Height), Is.EqualTo(Heights.GroundMetres).Within(Tolerance));
        }

        [Test]
        public void LastBayIsEmpty()
        {
            var hay = StraightCut.PointsOf(Homestead.DutchBarnRaised(), Surface.Straw);
            var filled = (DutchBarn.Bays - EmptyBays) * DutchBarn.BayMetres;
            Assert.That(hay.Max(point => point.East), Is.LessThan(filled));
        }
    }
}
