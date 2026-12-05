using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Obstructions
{
    public static class ChainLink
    {
        public const double PitchMetres = 0.115;
        private const double HalfLengthMetres = 0.075;
        private const double HalfWidthMetres = 0.04;
        private const double BarRadiusMetres = 0.013;
        private const int BarSides = 5;
        private const int PointsRoundEachEnd = 5;
        private const double HalfTurnRadians = Math.PI;
        private const double QuarterTurnRadians = Math.PI / 2;
        private const double Half = 0.5;
        private static readonly double[] Ends = { 1, -1 };

        public static Shape Between(WorldPoint from, WorldPoint to, bool isLyingFlat)
        {
            var along = Offset.Between(from, to).Normalised;
            var flat = along.Cross(Offset.Up).Normalised;
            var across = isLyingFlat ? flat : flat.Cross(along).Normalised;
            var middle = (Offset.Between(from, to) * Half).From(from);
            var loop = new List<WorldPoint>();
            foreach (var end in Ends) loop.AddRange(RoundTheEnd(middle, along * end, across * end));
            return Tube.Around(loop, BarRadiusMetres, BarSides);
        }

        private static IEnumerable<WorldPoint> RoundTheEnd(WorldPoint middle, Offset along, Offset across)
        {
            var endCentre = (along * (HalfLengthMetres - HalfWidthMetres)).From(middle);
            for (var point = 0; point < PointsRoundEachEnd; point++)
            {
                var turned = HalfTurnRadians * point / (PointsRoundEachEnd - 1) - QuarterTurnRadians;
                var reach = along * (Math.Cos(turned) * HalfWidthMetres) + across * (Math.Sin(turned) * HalfWidthMetres);
                yield return reach.From(endCentre);
            }
        }
    }
}
