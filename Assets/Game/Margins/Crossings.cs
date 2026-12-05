using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Margins
{
    public sealed class Crossings
    {
        private const double BesideTheCutMetres = 20;

        private readonly List<double> alongs = new List<double>();

        public static Crossings Of(GroundLine cut, IEnumerable<GroundLine> lines)
        {
            var crossings = new Crossings();
            var crossers = lines.SelectMany(line => line.Points).ToList();
            var distances = cut.DistancesAlong();
            for (var point = 0; point < cut.Count; point++) crossings.AddIfCrossed(cut[point], distances[point], crossers);
            return crossings;
        }

        public void AddLanding(double along)
        {
            for (var step = -1; step <= 1; step++) alongs.Add(along + step * BesideTheCutMetres);
        }

        public bool IsWithin(double along, double clearMetres)
        {
            return alongs.Any(crossing => Math.Abs(crossing - along) < clearMetres);
        }

        private void AddIfCrossed(GroundPoint place, double along, IReadOnlyList<GroundPoint> crossers)
        {
            var isCrossed = crossers.Any(crosser => IsBeside(crosser, place));
            if (isCrossed) alongs.Add(along);
        }

        private static bool IsBeside(GroundPoint crosser, GroundPoint place)
        {
            var east = crosser.East - place.East;
            var north = crosser.North - place.North;
            return east * east + north * north < BesideTheCutMetres * BesideTheCutMetres;
        }
    }
}
