using System;
using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Rivers
{
    public static class Grading
    {
        private const double GradedOverMetres = 40;
        private const double Smoothing = 3;
        private const double Twice = 2;

        public static List<Station> DownTo(List<Station> stations, Meeting meeting)
        {
            var length = stations[stations.Count - 1].Along;
            var joined = meeting.Joined;
            var joinedWater = joined.WaterMetres + RiverHeights.JoiningWaterStandsProudMetres;
            return stations.Select(station => Graded(station, FromTheMeeting(station, meeting, length), joinedWater)).ToList();
        }

        private static double FromTheMeeting(Station station, Meeting meeting, double length)
        {
            return meeting.IsAtTheMouth ? station.Along : length - station.Along;
        }

        private static Station Graded(Station station, double fromTheMeeting, double joinedWaterMetres)
        {
            var fraction = Math.Clamp(fromTheMeeting / GradedOverMetres, 0, 1);
            var eased = fraction * fraction * (Smoothing - Twice * fraction);
            var water = joinedWaterMetres + (station.WaterMetres - joinedWaterMetres) * eased;
            return station.WithWaterAt(water);
        }
    }
}
