using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Woods;

namespace ShallowWater.Tests
{
    public sealed class WatersideTreesTests
    {
        private const double QuarterTurnRadians = Math.PI / 2;
        private const double FullTurnRadians = 2 * Math.PI;
        private const double WoodReachMetres = 5000;

        private static readonly Offside Offside = WindingCut.OffsideWith(WindingCut.RoadAcross);
        private static readonly IReadOnlyList<Tree> Trees = WatersideTrees.Along(Offside, new List<Area>());

        private static double OffTheWaterBearing(Tree tree)
        {
            var leaning = tree.TurnRadians + TreeLean.BearingOf(tree.Form);
            var water = WindingCut.WaterAt(tree.Position);
            var toTheWater = Offside.BearingToTheWater(water.Along);
            var apart = Math.Abs(leaning - toTheWater) % FullTurnRadians;
            return Math.Min(apart, FullTurnRadians - apart);
        }

        private static double BarkFromTheMiddle(Tree tree)
        {
            var water = WindingCut.WaterAt(tree.Position);
            var form = TreeForms.All[tree.Form];
            return Math.Abs(water.Across) - form.TrunkRadiusMetres * tree.Scale;
        }

        private static Area EverywhereAWood()
        {
            var corners = new[]
            {
                new GroundPoint(-WoodReachMetres, -WoodReachMetres), new GroundPoint(WoodReachMetres, -WoodReachMetres),
                new GroundPoint(WoodReachMetres, 2 * WoodReachMetres), new GroundPoint(-WoodReachMetres, 2 * WoodReachMetres)
            };
            return new Area(new GroundRing(corners), new List<GroundRing>());
        }

        [Test]
        public void AlderAndWillowArePlanted()
        {
            var species = Trees.Select(tree => TreeForms.All[tree.Form]).Select(form => form.Species).Distinct();
            Assert.That(species, Is.EquivalentTo(new[] { TreeSpecies.Alder, TreeSpecies.Willow }));
        }

        [Test]
        public void TrunksStandClearOfWater()
        {
            var nearest = Trees.Min(BarkFromTheMiddle);
            Assert.That(nearest, Is.GreaterThan(WindingCut.HalfWidth));
        }

        [Test]
        public void TreesStandOnTheBank()
        {
            Assert.That(Trees.Select(tree => tree.FootMetres).Distinct(), Is.EqualTo(new[] { Heights.BankTopMetres }));
        }

        [Test]
        public void TreesLeanOverTheWater()
        {
            Assert.That(Trees.Max(OffTheWaterBearing), Is.LessThan(QuarterTurnRadians));
        }

        [Test]
        public void HardEdgesStayOpen()
        {
            var onAHardEdge = Trees.Select(tree => WindingCut.WaterAt(tree.Position)).Count(WindingCut.IsOnAHardEdge);
            Assert.That(onAHardEdge, Is.Zero);
        }

        [Test]
        public void WoodsKeepTheirOwnTrees()
        {
            Assert.That(WatersideTrees.Along(Offside, new[] { EverywhereAWood() }), Is.Empty);
        }

        [Test]
        public void PollardsStayPollardsFarOff()
        {
            var forms = TreeForms.All.ToList();
            var pollard = forms.FindIndex(form => form.IsPollarded);
            Assert.That(TreeForms.All[TreeForms.StandInFor(pollard)].IsPollarded, Is.True);
        }
    }
}
