using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Woods;

namespace ShallowWater.Game.Margins
{
    public static class WatersideTrees
    {
        private const int Seed = 1941;
        private const double StepMetres = 1;
        private const double ClearOfCrossingsMetres = 28;
        private const double LoneTreesPerMetre = 0.005;
        private const double SmallestScale = 0.8;
        private const double ScaleRange = 0.4;
        private const double LeanSpreadRadians = 0.5;
        private const double Half = 0.5;

        public static IReadOnlyList<Tree> Along(Bank offside, IReadOnlyList<Area> woods)
        {
            return Along(offside, woods, MarginGrowth.At);
        }

        public static IReadOnlyList<Tree> Along(IWaterside offside, IReadOnlyList<Area> woods, Func<double, MarginGrowth> growthAt)
        {
            var random = new Random(Seed);
            var trees = new List<Tree>();
            var nextAt = double.MinValue;
            foreach (var along in offside.WildAlongs(StepMetres, ClearOfCrossingsMetres).Where(along => along >= nextAt))
            {
                var stand = StandAt(growthAt(along), random);
                if (stand == null) continue;
                nextAt = along + stand.SpacingMetres * (1 + random.NextDouble());
                var foot = offside.TreeFootAt(along, stand.FromTheWaterMetres * (1 + random.NextDouble() * stand.Stagger));
                var isInAWood = woods.Any(wood => wood.IsAround(foot.Place));
                if (isInAWood) continue;
                trees.Add(Planted(stand, foot.Place, offside.BearingToTheWater(along), random).StandingAt(foot.Height));
            }
            return trees;
        }

        private static WatersideStand StandAt(MarginGrowth growth, Random random)
        {
            var roll = random.NextDouble();
            if (roll < growth.Trees) return WatersideStand.InATreeLine(random);
            if (roll < growth.Pollards) return WatersideStand.PollardRow;
            var isALoneTree = random.NextDouble() < LoneTreesPerMetre;
            return isALoneTree ? WatersideStand.Alone(random) : null;
        }

        private static Tree Planted(WatersideStand stand, GroundPoint place, double bearingToTheWater, Random random)
        {
            var form = TreeForms.OneOf(stand.Habit, random);
            var scale = SmallestScale + random.NextDouble() * ScaleRange;
            var leaning = bearingToTheWater + (random.NextDouble() - Half) * LeanSpreadRadians;
            return new Tree(place, scale, leaning - TreeLean.BearingOf(form), form);
        }
    }
}
