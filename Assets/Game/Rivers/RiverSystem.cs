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
            var waters = traced.Select(water => JoinedWater.Of(water, traced)).ToList();
            var drawable = waters.Where(water => water.Shortened.Line.IsDrawable);
            return new RiverSystem(drawable.Select(water => ReachOf(water, waters)).ToList());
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
