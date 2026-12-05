using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public sealed class Railway
    {
        private readonly Centreline centreline;
        private readonly double[] levels;

        public Railway(GroundLine line, IEnumerable<double> levelsAboveTheGround)
        {
            centreline = new Centreline(line);
            var onTheGround = Enumerable.Repeat(TrackBed.OnTheGroundMetres, line.Count);
            levels = levelsAboveTheGround.Concat(onTheGround).Take(line.Count).ToArray();
        }

        public GroundLine Line => centreline.Line;
        public IReadOnlyList<double> Distances => centreline.Distances;
        public double LengthMetres => centreline.LengthMetres;
        public double DeepestEarthworkMetres => levels.Max(level => Math.Abs(level));
        public double ReachMetres => TrackBed.CessEdgeMetres + DeepestEarthworkMetres * TrackBed.BatterRunPerMetre;

        public double LevelAt(double along)
        {
            var distances = centreline.Distances;
            var clamped = Math.Clamp(along, 0, LengthMetres);
            var found = Array.BinarySearch((double[])distances, clamped);
            var before = Math.Clamp(found >= 0 ? found : ~found - 1, 0, levels.Length - 2);
            var share = (clamped - distances[before]) / (distances[before + 1] - distances[before]);
            return levels[before] + (levels[before + 1] - levels[before]) * share;
        }

        public double CessMetresAt(double along)
        {
            return TrackBed.CessMetresFor(LevelAt(along));
        }

        public double RailMetresAt(double along)
        {
            return CessMetresAt(along) + TrackBed.BallastDepthMetres;
        }

        public bool IsSunkBetween(double from, double to)
        {
            return LevelAt(from) + LevelAt(to) < TrackBed.SunkBelowMetres * 2;
        }

        public GroundPoint Place(double along, double across)
        {
            return centreline.Offset(along, across);
        }

        public WorldPoint World(TrackPoint point)
        {
            var place = Place(point.Along, point.Across);
            return new WorldPoint(place.East, point.HeightMetres, place.North);
        }

        public Covering CoveringFrom(int firstPoint, int pointCount)
        {
            var places = Line.Points.Skip(firstPoint).Take(pointCount);
            var deepest = levels.Skip(firstPoint).Take(pointCount).Max(level => Math.Abs(level));
            return new Covering(new GroundLine(places), TrackBed.CessEdgeMetres + deepest * TrackBed.BatterRunPerMetre);
        }

        public Span Between(GroundPoint oneEnd, GroundPoint otherEnd)
        {
            var from = centreline.NearestWithin(oneEnd, centreline.Whole);
            var to = centreline.NearestWithin(otherEnd, centreline.Whole);
            return new Span(Math.Min(from.Along, to.Along), Math.Max(from.Along, to.Along));
        }
    }
}
