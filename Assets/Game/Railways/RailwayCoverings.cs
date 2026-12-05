using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Game.Railways
{
    public static class RailwayCoverings
    {
        private const int SegmentsToAPiece = 10;
        private const int PointsToAPiece = SegmentsToAPiece + 1;

        public static IEnumerable<Covering> Over(Railway railway)
        {
            var line = railway.Line;
            var pieces = Enumerable.Range(0, (line.SegmentCount + SegmentsToAPiece - 1) / SegmentsToAPiece);
            return pieces.Select(piece => railway.CoveringFrom(piece * SegmentsToAPiece, PointsToAPiece));
        }
    }
}
