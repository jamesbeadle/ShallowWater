using System;
using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Rivers
{
    public static class Openings
    {
        private const double ShoulderMetres = 1.5;
        private const double WiderThanTheArrival = 1.25;

        public static List<Station> For(List<Station> stations, Arrival arrival)
        {
            var foot = StationFoot.Nearest(stations, arrival.Place);
            var halfWidth = arrival.HalfWidthMetres * WiderThanTheArrival;
            var shoulder = halfWidth + ShoulderMetres;
            var opened = stations;
            foreach (var along in new[] { foot.Along - shoulder, foot.Along - halfWidth, foot.Along + halfWidth, foot.Along + shoulder })
            {
                opened = WithAStationAt(opened, along);
            }
            return opened.Select(station => IsWithin(station, foot.Along, halfWidth) ? station.OpenedOn(foot.Side) : station).ToList();
        }

        private static bool IsWithin(Station station, double along, double halfWidth)
        {
            return Math.Abs(station.Along - along) <= halfWidth;
        }

        private static List<Station> WithAStationAt(List<Station> stations, double along)
        {
            var after = stations.FindIndex(station => station.Along > along);
            var isBeyondTheEnds = after <= 0;
            if (isBeyondTheEnds) return stations;
            var before = stations[after - 1];
            var next = stations[after];
            var fraction = (along - before.Along) / (next.Along - before.Along);
            var added = new List<Station>(stations);
            added.Insert(after, before.PartWayTo(next, fraction));
            return added;
        }
    }
}
