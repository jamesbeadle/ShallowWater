using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Margins;

namespace ShallowWater.Tests
{
    public sealed class MarginPlantingTests
    {
        private static readonly IReadOnlyList<MarginTuft> Tufts = MarginPlanting.Along(WindingCut.OffsideWith(WindingCut.RoadAcross));

        private static readonly IReadOnlyList<WaterPosition> Feet = Tufts.Select(tuft => tuft.Foot).Select(foot => WindingCut.WaterAt(foot.Place)).ToList();

        private static double MeanHeightOf(MarginPlant plant)
        {
            return Tufts.Where(tuft => tuft.Plant == plant).Average(tuft => tuft.HeightMetres);
        }

        [Test]
        public void EveryPlantGrows()
        {
            var grown = Tufts.Select(tuft => tuft.Plant).Distinct();
            Assert.That(grown, Is.EquivalentTo(new[] { MarginPlant.Reed, MarginPlant.Reedmace, MarginPlant.Sedge }));
        }

        [Test]
        public void NothingGrowsInTheChannel()
        {
            var nearest = Feet.Min(foot => System.Math.Abs(foot.Across));
            Assert.That(nearest, Is.GreaterThanOrEqualTo(WindingCut.HalfWidth));
        }

        [Test]
        public void HardEdgesStayBare()
        {
            var onAHardEdge = Feet.Count(WindingCut.IsOnAHardEdge);
            Assert.That(onAHardEdge, Is.Zero);
        }

        [Test]
        public void ACrossingStaysBare()
        {
            var nearest = Feet.Min(foot => System.Math.Abs(foot.Along - WindingCut.RoadAlong));
            Assert.That(nearest, Is.GreaterThan(MarginPlanting.ClearOfCrossingsMetres / 2));
        }

        [Test]
        public void ReedsOvertopTheSedge()
        {
            Assert.That(MeanHeightOf(MarginPlant.Reed), Is.GreaterThan(MeanHeightOf(MarginPlant.Sedge)));
        }

        [Test]
        public void BedsGrowTheSameAgain()
        {
            var again = MarginPlanting.Along(WindingCut.OffsideWith(WindingCut.RoadAcross));
            Assert.That(again.Count, Is.EqualTo(Tufts.Count));
        }
    }
}
