using System;
using System.Collections.Generic;

namespace ShallowWater.Game.Ground
{
    public static class LineCrossings
    {
        private const double TooParallel = 1e-9;
        private const double Start = 0;
        private const double End = 1;

        public static List<LineCrossing> Of(GroundLine line, GroundLine crosser)
        {
            var crossings = new List<LineCrossing>();
            var distances = line.DistancesAlong();
            for (var segment = 0; segment < line.SegmentCount; segment++)
            {
                for (var crossed = 0; crossed < crosser.SegmentCount; crossed++)
                {
                    AddIfCrossed(crossings, line, segment, distances[segment], crosser[crossed], crosser[crossed + 1]);
                }
            }
            return crossings;
        }

        private static void AddIfCrossed(List<LineCrossing> crossings, GroundLine line, int segment, double alongAtTheStart, GroundPoint from, GroundPoint to)
        {
            var run = line[segment + 1] - line[segment];
            var crosserRun = to - from;
            var turn = run.Cross(crosserRun);
            var isParallel = Math.Abs(turn) < TooParallel;
            if (isParallel) return;
            var toTheCrosser = from - line[segment];
            var share = toTheCrosser.Cross(crosserRun) / turn;
            var crosserShare = toTheCrosser.Cross(run) / turn;
            var isBeforeTheNextSegment = share < End;
            var isCrossed = IsWithin(share) && isBeforeTheNextSegment && IsWithin(crosserShare);
            if (!isCrossed) return;
            var sine = Math.Abs(turn) / (run.Length * crosserRun.Length);
            crossings.Add(new LineCrossing(alongAtTheStart + share * run.Length, sine));
        }

        private static bool IsWithin(double share)
        {
            return share >= Start && share <= End;
        }
    }
}
