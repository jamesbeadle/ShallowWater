using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class Meanders
    {
        private const int SmoothedOverPointsEachWay = 2;
        private const double SharpBendInWidths = 3;
        private const double GentlestSharpBendMetres = 25;
        private const double Half = 0.5;
        private const double Straight = 0;
        private const double Sharpest = 1;

        public static double[] BendsOf(GroundLine line, double widthMetres)
        {
            var sharpBendMetres = Math.Max(SharpBendInWidths * widthMetres, GentlestSharpBendMetres);
            var turning = TurningPerMetre(line);
            var bends = new double[line.Count];
            for (var index = 0; index < line.Count; index++)
            {
                bends[index] = Math.Clamp(SmoothedAt(turning, index) * sharpBendMetres, -Sharpest, Sharpest);
            }
            return bends;
        }

        private static double[] TurningPerMetre(GroundLine line)
        {
            var distances = line.DistancesAlong();
            var turning = new double[line.Count];
            for (var index = 1; index < line.SegmentCount; index++)
            {
                var incoming = line.Direction(index - 1);
                var run = (distances[index + 1] - distances[index - 1]) * Half;
                turning[index] = incoming.Cross(line.Direction(index)) / run;
            }
            return turning;
        }

        private static double SmoothedAt(double[] turning, int index)
        {
            var first = Math.Max(0, index - SmoothedOverPointsEachWay);
            var last = Math.Min(turning.Length - 1, index + SmoothedOverPointsEachWay);
            var sum = Straight;
            for (var near = first; near <= last; near++) sum += turning[near];
            return sum / (last - first + 1);
        }
    }
}
