using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class RiverSectionTests
    {
        private const double RightIsOutside = 1;
        private const double Straight = 0;
        private const int RightWaterEdge = 4;
        private const int RightMarginTop = 5;
        private const int LeftWaterEdge = 3;
        private const int LeftMarginTop = 2;

        private static readonly GroundPoint Centre = new GroundPoint(0, 0);
        private static readonly GroundPoint East = new GroundPoint(1, 0);

        private Watercourse river;

        [SetUp]
        public void TraceTheRiver()
        {
            river = Waters.RiverRunningNorth();
        }

        [Test]
        public void WaterLiesBelowTheMeadow()
        {
            var section = SectionAt(Straight);
            Assert.That(section[RightWaterEdge].Height, Is.LessThan(RiverHeights.MeadowMetres));
            Assert.That(section[RiverSection.RightBankTop].Height, Is.EqualTo(RiverHeights.MeadowMetres));
        }

        [Test]
        public void GroundOpensAboveEveryBank()
        {
            var section = SectionAt(Straight);
            var highest = section.Max(edge => edge.Height + edge.RoughnessMetres);
            Assert.That(highest, Is.LessThan(RiverHeights.OpeningInTheGroundMetres));
        }

        [Test]
        public void OutsideBankIsCutSteep()
        {
            var section = SectionAt(RightIsOutside);
            var cutRun = section[RiverSection.RightBankTop].Offset - section[RightMarginTop].Offset;
            var shelvingRun = section[LeftMarginTop].Offset - section[RiverSection.LeftBankTop].Offset;
            Assert.That(cutRun, Is.LessThan(shelvingRun));
        }

        [Test]
        public void InsideOfABendShoals()
        {
            var section = SectionAt(RightIsOutside);
            var shoal = section[LeftWaterEdge].Offset - section[LeftMarginTop].Offset;
            var margin = section[RightMarginTop].Offset - section[RightWaterEdge].Offset;
            Assert.That(shoal, Is.GreaterThan(margin));
        }

        [Test]
        public void BanksStayWithinTheReach()
        {
            var section = SectionAt(-RightIsOutside);
            Assert.That(section[RiverSection.RightBankTop].Offset, Is.LessThanOrEqualTo(river.ReachMetres));
            Assert.That(section[RiverSection.LeftBankTop].Offset, Is.GreaterThanOrEqualTo(-river.ReachMetres));
        }

        private BandEdge[] SectionAt(double bend)
        {
            return RiverSection.Across(river, new Station(Centre, East, 0, bend, river.WaterMetres));
        }
    }
}
