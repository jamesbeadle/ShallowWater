using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class ReachStations
    {
        private const double Half = 0.5;
        private const int Two = 2;

        public static List<Station> Along(Watercourse water)
        {
            var line = water.Line;
            var tangents = line.Tangents();
            var distances = line.DistancesAlong();
            var bends = Meanders.BendsOf(line, water.WidthMetres);
            var stations = new List<Station>(line.Count);
            for (var index = 0; index < line.Count; index++)
            {
                var spread = Ribbon.MiterAt(line, tangents, index);
                stations.Add(new Station(line[index], spread, distances[index], bends[index], water.WaterMetres));
            }
            return stations;
        }

        public static Station At(IReadOnlyList<Station> stations, double along)
        {
            var after = FirstBeyond(stations, along);
            var before = stations[after - 1];
            var next = stations[after];
            var fraction = Math.Clamp((along - before.Along) / (next.Along - before.Along), 0, 1);
            var nearer = fraction < Half ? before : next;
            return before.PartWayTo(next, fraction).OpenedOn(nearer.OpenSide);
        }

        private static int FirstBeyond(IReadOnlyList<Station> stations, double along)
        {
            var low = 1;
            var high = stations.Count - 1;
            while (low < high)
            {
                var middle = (low + high) / Two;
                var isBeyond = stations[middle].Along >= along;
                if (isBeyond) high = middle;
                if (!isBeyond) low = middle + 1;
            }
            return low;
        }
    }
}
