using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Wildlife
{
    public static class Refuges
    {
        private const int OneFewer = 1;

        public static int Another(IReadOnlyList<WorldPoint> stations, int at, Random random)
        {
            var hasNowhereElse = stations.Count <= OneFewer;
            if (hasNowhereElse) return at;
            var other = random.Next(stations.Count - OneFewer);
            return other >= at ? other + OneFewer : other;
        }

        public static int FartherOfTwo(IReadOnlyList<WorldPoint> stations, int at, WorldPoint danger, Random random)
        {
            var first = Another(stations, at, random);
            var second = Another(stations, at, random);
            var isTheFirstFarther = AwayFrom(danger, stations[first]) >= AwayFrom(danger, stations[second]);
            return isTheFirstFarther ? first : second;
        }

        private static double AwayFrom(WorldPoint danger, WorldPoint station)
        {
            return Offset.Between(danger, station).Length;
        }
    }
}
