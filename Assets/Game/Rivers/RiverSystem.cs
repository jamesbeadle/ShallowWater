using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Rivers
{
    public sealed class RiverSystem
    {
        private RiverSystem(IReadOnlyList<Reach> reaches)
        {
            Reaches = reaches;
        }

        public IReadOnlyList<Reach> Reaches { get; }

        public static RiverSystem Of(IReadOnlyList<Watercourse> traced)
        {
            return Of(traced, new Covering[0]);
        }

        public static RiverSystem Of(IReadOnlyList<Watercourse> traced, IReadOnlyList<Covering> coverings)
        {
            var waters = traced.Select(water => JoinedWater.Of(water, traced)).ToList();
            var drawable = waters.Where(water => water.IsDrawable);
            var reaches = drawable.Select(water => ReachOf(water, waters));
            return new RiverSystem(reaches.SelectMany(reach => Culverted(reach, coverings)).ToList());
        }

        private static IEnumerable<Reach> Culverted(Reach reach, IReadOnlyList<Covering> coverings)
        {
            var water = reach.Water;
            if (!water.IsABrook) return new[] { reach };
            return ReachPieces.Between(reach, Culverts.Under(reach, coverings));
        }

        private static Reach ReachOf(JoinedWater water, List<JoinedWater> waters)
        {
            var stations = ReachStations.Along(water.Shortened);
            foreach (var meeting in water.Meetings) stations = Grading.DownTo(stations, meeting);
            foreach (var arrival in waters.SelectMany(other => other.ArrivalsAt(water.Traced))) stations = Openings.For(stations, arrival);
            return new Reach(water.Shortened, stations);
        }
    }
}
