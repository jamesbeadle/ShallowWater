using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class Footbridges
    {
        private const double ClearOfTheReachEndsMetres = 6;

        public static List<Footbridge> Over(RiverSystem system, IReadOnlyList<GroundLine> footpaths)
        {
            var bridges = new List<Footbridge>();
            foreach (var reach in system.Reaches.Where(IsABrook)) bridges.AddRange(Over(reach, footpaths));
            return bridges;
        }

        private static bool IsABrook(Reach reach)
        {
            var water = reach.Water;
            return water.IsABrook;
        }

        private static IEnumerable<Footbridge> Over(Reach reach, IReadOnlyList<GroundLine> footpaths)
        {
            var water = reach.Water;
            var foot = reach.Foot;
            var head = reach.Head;
            var bridgeable = new Span(foot.Along + ClearOfTheReachEndsMetres, head.Along - ClearOfTheReachEndsMetres);
            var crossings = footpaths.SelectMany(footpath => LineCrossings.Of(water.Line, footpath));
            foreach (var crossing in crossings.Where(crossing => bridgeable.IsAround(crossing.Along)))
            {
                yield return new Footbridge(water, ReachStations.At(reach.Stations, crossing.Along));
            }
        }
    }
}
