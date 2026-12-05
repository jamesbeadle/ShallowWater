using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Roads;

namespace ShallowWater.Game.Railways
{
    public static class Crossers
    {
        private const double FootwayMetres = 1.5;
        private const double TowpathBeyondTheChannelMetres = 3.5;

        public static IEnumerable<Crosser> OfRoads(IEnumerable<Road> roads)
        {
            return roads.Select(road => new Crosser(road.Line, road.HalfWidthMetres + FootwayMetres, CrosserKind.Road));
        }

        public static IEnumerable<Crosser> OfCanals(IEnumerable<GroundLine> canals)
        {
            var reach = PoundLimits.ChannelHalfWidthMetres + TowpathBeyondTheChannelMetres;
            return canals.Select(canal => new Crosser(canal, reach, CrosserKind.Water));
        }

        public static IEnumerable<Crosser> OfRivers(IEnumerable<Watercourse> waters)
        {
            var rivers = waters.Where(water => water.IsARiver);
            return rivers.Select(river => new Crosser(river.Line, river.ReachMetres, CrosserKind.Water));
        }

        public static IEnumerable<Crosser> OfRailways(IEnumerable<Railway> railways)
        {
            return railways.Select(railway => new Crosser(railway.Line, TrackBed.CessEdgeMetres, CrosserKind.Railway));
        }
    }
}
