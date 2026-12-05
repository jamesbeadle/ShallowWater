using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Walking;

namespace ShallowWater.Game.Rivers
{
    public static class BrookBarriers
    {
        private const double Half = 0.5;
        private const double RoomToCrossMetres = 0.45;
        private const double ShortestBarrierMetres = 1;

        public static void AddTo(WaterLines water, RiverSystem system, IReadOnlyList<Footbridge> bridges)
        {
            foreach (var reach in system.Reaches) AddTo(water, reach, bridges);
        }

        private static void AddTo(WaterLines water, Reach reach, IReadOnlyList<Footbridge> bridges)
        {
            var brook = reach.Water;
            if (!brook.IsABrook) return;
            var halfWidth = brook.WidthMetres * Half;
            var clear = halfWidth + RoomToCrossMetres;
            var foot = reach.Foot;
            var head = reach.Head;
            var from = foot.Along + halfWidth;
            foreach (var bridge in bridges.Where(bridge => bridge.IsOver(reach)).OrderBy(bridge => bridge.Along))
            {
                AddBarrier(water, reach, new Span(from, bridge.Along - clear), halfWidth);
                from = bridge.Along + clear;
            }
            AddBarrier(water, reach, new Span(from, head.Along - halfWidth), halfWidth);
        }

        private static void AddBarrier(WaterLines water, Reach reach, Span span, double halfWidth)
        {
            var isTooShort = span.Length < ShortestBarrierMetres;
            if (isTooShort) return;
            var stations = reach.Stations;
            var between = stations.Where(station => station.Along > span.From && station.Along < span.To);
            var ends = new[] { ReachStations.At(stations, span.From), ReachStations.At(stations, span.To) };
            var along = new[] { ends[0] }.Concat(between).Append(ends[1]);
            water.Add(new GroundLine(along.Select(station => station.Centre)), halfWidth);
        }
    }
}
