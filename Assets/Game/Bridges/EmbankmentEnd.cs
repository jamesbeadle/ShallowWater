using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class EmbankmentEnd
    {
        private const int Steps = 8;
        private const double QuarterTurn = Math.PI / 2;
        private const double WellAboveMetres = 200;

        public static Shape Around(DeckStation atThePier, double side, double flank)
        {
            var top = atThePier.Shoulder(flank);
            var outwards = atThePier.Rightwards * flank;
            var towardsTheCanal = atThePier.Onwards * -side;
            var rows = new List<IReadOnlyList<WorldPoint>>();
            for (var step = 0; step <= Steps; step++)
            {
                var turned = QuarterTurn * step / Steps;
                var reach = (outwards * Math.Cos(turned) + towardsTheCanal * Math.Sin(turned)) * atThePier.BatterMetres;
                var toe = top.Place + reach;
                rows.Add(new[] { top, new WorldPoint(toe.East, Heights.GroundMetres, toe.North) });
            }
            return Loft.Over(rows, new WorldPoint(top.East, WellAboveMetres, top.North));
        }
    }
}
