using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Pound;

namespace ShallowWater.Tests
{
    public sealed class TowpathFringeTests
    {
        private const double ATowingLineClearsMetres = 0.8;

        private static readonly IReadOnlyList<MarginTuft> Tufts = MarginPlanting.BesideThePath(WindingCut.TowpathSideWith(WindingCut.RoadAcross));

        private static readonly IReadOnlyList<WaterPosition> Feet = Tufts.Select(tuft => tuft.Foot).Select(foot => WindingCut.WaterAt(foot.Place)).ToList();

        [Test]
        public void OnlySedgeAndRushGrow()
        {
            var grown = Tufts.Select(tuft => tuft.Plant).Distinct();
            Assert.That(grown, Is.EquivalentTo(new[] { MarginPlant.Sedge, MarginPlant.Rush }));
        }

        [Test]
        public void TowingLinesClearEveryTuft()
        {
            var tallest = Tufts.Max(tuft => tuft.HeightMetres);
            Assert.That(tallest, Is.LessThan(ATowingLineClearsMetres));
        }

        [Test]
        public void TuftsKeepToTowpathSide()
        {
            var sides = Feet.Select(foot => System.Math.Sign(foot.Across)).Distinct();
            Assert.That(sides, Is.EquivalentTo(new[] { (int)PoundLimits.TowpathSide }));
        }

        [Test]
        public void FringeKeepsToWaterEdge()
        {
            var reaches = Feet.Select(foot => System.Math.Abs(foot.Across) - WindingCut.HalfWidth).ToList();
            Assert.That(reaches.Min(), Is.GreaterThanOrEqualTo(0));
            Assert.That(reaches.Max(), Is.LessThan(CanalSection.SoftEdgeWidthMetres));
        }

        [Test]
        public void HardEdgesStayBare()
        {
            var onAHardEdge = Feet.Count(foot => WindingCut.Stretches.Where(stretch => stretch.IsAround(foot.Along)).All(stretch => stretch.HasHardEdge));
            Assert.That(onAHardEdge, Is.Zero);
        }

        [Test]
        public void OffsideGrowsNoRush()
        {
            var offside = MarginPlanting.Along(WindingCut.OffsideWith(WindingCut.RoadAcross));
            Assert.That(offside.Select(tuft => tuft.Plant), Has.None.EqualTo(MarginPlant.Rush));
        }
    }
}
