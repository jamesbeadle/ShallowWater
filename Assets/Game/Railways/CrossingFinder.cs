using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public static class CrossingFinder
    {
        private const double SquarestSkewedCrossing = 0.3;

        public static List<Crossing> Of(Railway railway, IEnumerable<Crosser> crossers)
        {
            var found = crossers.SelectMany(crosser => Of(railway, crosser));
            return found.OrderBy(crossing => crossing.Along).ToList();
        }

        private static IEnumerable<Crossing> Of(Railway railway, Crosser crosser)
        {
            var rails = railway.Line;
            var isTheRailwayItself = ReferenceEquals(rails, crosser.Line);
            if (isTheRailwayItself) yield break;
            for (var railSegment = 0; railSegment < rails.SegmentCount; railSegment++)
            {
                foreach (var crossing in OnSegment(railway, railSegment, crosser)) yield return crossing;
            }
        }

        private static IEnumerable<Crossing> OnSegment(Railway railway, int railSegment, Crosser crosser)
        {
            var rails = railway.Line;
            var crossed = crosser.Line;
            var railStart = rails[railSegment];
            var railRun = rails[railSegment + 1] - railStart;
            for (var segment = 0; segment < crossed.SegmentCount; segment++)
            {
                var run = crossed[segment + 1] - crossed[segment];
                var heading = run.Normalised;
                var share = ShareAlong(railStart, railRun, crossed[segment], run);
                var squareness = Math.Abs(heading.Cross(rails.Direction(railSegment)));
                var isCrossed = share.HasValue && squareness > SquarestSkewedCrossing;
                if (!isCrossed) continue;
                var along = railway.Distances[railSegment] + railRun.Length * share.Value;
                yield return Crossing.Where(crosser, heading, rails.Direction(railSegment), along);
            }
        }

        private static double? ShareAlong(GroundPoint railStart, GroundPoint railRun, GroundPoint start, GroundPoint run)
        {
            var spread = railRun.Cross(run);
            var isParallel = Math.Abs(spread) < double.Epsilon;
            if (isParallel) return null;
            var apart = start - railStart;
            var alongTheRails = apart.Cross(run) / spread;
            var alongTheCrosser = apart.Cross(railRun) / spread;
            var isWithinBoth = alongTheRails >= 0 && alongTheRails < 1 && alongTheCrosser >= 0 && alongTheCrosser < 1;
            return isWithinBoth ? alongTheRails : (double?)null;
        }
    }
}
