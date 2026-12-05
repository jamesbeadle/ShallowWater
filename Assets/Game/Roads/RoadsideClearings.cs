using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Railways;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Game.Roads
{
    public sealed class RoadsideClearings
    {
        private const int NotARoad = -1;
        private const int SegmentsPerChunk = 16;
        private const double JunctionMouthMetres = 3;
        private const double BesideTheWaterMetres = 4.5;
        private const double BesideTheRiverMetres = 3;
        private const double BesideTheRailwayMetres = 3;
        private const double BesideADriveMetres = 3;
        private const double Half = 0.5;

        private readonly List<ClearedChunk> chunks = new List<ClearedChunk>();

        public void ClearAroundThePound(GroundLine pound)
        {
            ClearAround(pound, CanalSection.OuterReachMetres + BesideTheWaterMetres, NotARoad);
        }

        public void ClearAroundCanal(GroundLine canal)
        {
            ClearAround(canal, PoundLimits.ChannelHalfWidthMetres + BesideTheWaterMetres, NotARoad);
        }

        public void ClearAroundTheRiver(Watercourse river)
        {
            ClearAround(river.Line, river.ReachMetres + BesideTheRiverMetres, NotARoad);
        }

        public void ClearAroundTheRailway(Railway railway)
        {
            ClearAround(railway.Line, railway.ReachMetres + BesideTheRailwayMetres, NotARoad);
        }

        public void ClearAroundRoad(Road road)
        {
            ClearAround(road.Line, road.HalfWidthMetres + JunctionMouthMetres, road.Index);
        }

        public void ClearAroundADrive(GroundLine drive)
        {
            ClearAround(drive, BesideADriveMetres, NotARoad);
        }

        public bool IsCleared(GroundPoint place, Road road)
        {
            var roadIndex = road.Index;
            return chunks.Any(chunk => chunk.Owner != roadIndex && chunk.IsNear(place));
        }

        private void ClearAround(GroundLine line, double reachMetres, int owner)
        {
            var points = line.Points;
            for (var start = 0; start < line.SegmentCount; start += SegmentsPerChunk)
            {
                var count = Math.Min(SegmentsPerChunk + 1, points.Count - start);
                chunks.Add(new ClearedChunk(points.Skip(start).Take(count).ToList(), reachMetres, owner));
            }
        }
    }
}
