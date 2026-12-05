using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public readonly struct StationFoot
    {
        private StationFoot(double along, double side, double distanceMetres)
        {
            Along = along;
            Side = side;
            DistanceMetres = distanceMetres;
        }

        public double Along { get; }
        public double Side { get; }
        public double DistanceMetres { get; }

        public static StationFoot Nearest(IReadOnlyList<Station> stations, GroundPoint place)
        {
            var nearest = Between(stations[0], stations[1], place);
            for (var index = 1; index + 1 < stations.Count; index++)
            {
                var foot = Between(stations[index], stations[index + 1], place);
                nearest = foot.DistanceMetres < nearest.DistanceMetres ? foot : nearest;
            }
            return nearest;
        }

        private static StationFoot Between(Station from, Station to, GroundPoint place)
        {
            var run = to.Centre - from.Centre;
            var fraction = Math.Clamp((place - from.Centre).Dot(run) / run.Dot(run), 0, 1);
            var foot = from.Centre + run * fraction;
            var towardsThePlace = place - foot;
            var isOnTheRight = towardsThePlace.Dot(run.RightAngleClockwise) > 0;
            var side = isOnTheRight ? RiverSection.RightSide : RiverSection.LeftSide;
            return new StationFoot(from.Along + (to.Along - from.Along) * fraction, side, towardsThePlace.Length);
        }
    }
}
