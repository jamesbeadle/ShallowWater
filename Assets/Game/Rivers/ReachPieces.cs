using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class ReachPieces
    {
        private const double ShortestPieceMetres = 2;

        public static List<Reach> Between(Reach reach, IReadOnlyList<Span> covered)
        {
            var whole = reach.Whole();
            var pieces = new List<Reach>();
            var from = whole.From;
            foreach (var span in covered)
            {
                AddPiece(pieces, reach, new Span(from, span.From), whole);
                from = span.To;
            }
            AddPiece(pieces, reach, new Span(from, whole.To), whole);
            return pieces;
        }

        private static void AddPiece(List<Reach> pieces, Reach reach, Span open, Span whole)
        {
            var isTooShort = open.Length < ShortestPieceMetres;
            if (isTooShort) return;
            var foot = ReachStations.At(reach.Stations, open.From);
            var head = ReachStations.At(reach.Stations, open.To);
            var between = reach.Stations.Where(station => station.Along > open.From && station.Along < open.To);
            var stations = new[] { foot }.Concat(between).Append(head).ToList();
            var mouths = new List<CulvertMouth>();
            var water = reach.Water;
            var isCutAtTheFoot = open.From > whole.From;
            var isCutAtTheHead = open.To < whole.To;
            var lookingUpstream = new CulvertMouth(water, foot, CulvertMouth.LookingUpstream);
            var lookingDownstream = new CulvertMouth(water, head, CulvertMouth.LookingDownstream);
            if (isCutAtTheFoot) mouths.Add(lookingUpstream);
            if (isCutAtTheHead) mouths.Add(lookingDownstream);
            pieces.Add(new Reach(water, stations, mouths));
        }
    }
}
