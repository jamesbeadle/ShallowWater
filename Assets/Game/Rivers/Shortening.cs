using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class Shortening
    {
        private const int Halvings = 16;
        private const double Halfway = 0.5;
        private const int FewestPointsLeft = 1;

        public static GroundLine ClearOf(GroundLine line, Watercourse joined, bool isAtTheMouth)
        {
            var upstream = isAtTheMouth ? line.Points.ToList() : line.Points.Reverse().ToList();
            var shortened = FromTheBankOf(joined, upstream);
            if (!isAtTheMouth) shortened.Reverse();
            return new GroundLine(shortened);
        }

        private static List<GroundPoint> FromTheBankOf(Watercourse joined, List<GroundPoint> upstream)
        {
            var within = upstream.TakeWhile(point => IsWithin(joined, point)).Count();
            var isSwallowed = upstream.Count - within < FewestPointsLeft;
            var startsClear = within == 0;
            if (isSwallowed || startsClear) return upstream;
            var onTheBank = BankBetween(joined, upstream[within - 1], upstream[within]);
            var shortened = new List<GroundPoint> { onTheBank };
            shortened.AddRange(upstream.Skip(within));
            return shortened;
        }

        private static GroundPoint BankBetween(Watercourse joined, GroundPoint inside, GroundPoint outside)
        {
            for (var halving = 0; halving < Halvings; halving++)
            {
                var middle = (inside + outside) * Halfway;
                var isInside = IsWithin(joined, middle);
                inside = isInside ? middle : inside;
                outside = isInside ? outside : middle;
            }
            return outside;
        }

        private static bool IsWithin(Watercourse joined, GroundPoint point)
        {
            var line = joined.Line;
            return line.DistanceTo(point) < joined.ReachMetres;
        }
    }
}
