using System.Collections.Generic;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public sealed class Reach
    {
        private const int FewestStations = 2;
        private static readonly CulvertMouth[] NoMouths = new CulvertMouth[0];

        public Reach(Watercourse water, IReadOnlyList<Station> stations) : this(water, stations, NoMouths)
        {
        }

        public Reach(Watercourse water, IReadOnlyList<Station> stations, IReadOnlyList<CulvertMouth> mouths)
        {
            Water = water;
            Stations = stations;
            Mouths = mouths;
        }

        public Watercourse Water { get; }
        public IReadOnlyList<Station> Stations { get; }
        public IReadOnlyList<CulvertMouth> Mouths { get; }
        public bool IsDrawable => Stations.Count >= FewestStations;
        public Station Foot => Stations[0];
        public Station Head => Stations[Stations.Count - 1];
        public bool IsCulverted => Mouths.Count > 0;

        public Span Whole()
        {
            var foot = Foot;
            var head = Head;
            return new Span(foot.Along, head.Along);
        }
    }
}
