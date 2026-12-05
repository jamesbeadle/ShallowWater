using System.Collections.Generic;

namespace ShallowWater.Game.Rivers
{
    public sealed class Reach
    {
        public Reach(Watercourse water, IReadOnlyList<Station> stations)
        {
            Water = water;
            Stations = stations;
        }

        public Watercourse Water { get; }
        public IReadOnlyList<Station> Stations { get; }
    }
}
