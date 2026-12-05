using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Steadings;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Farmyard
{
    public static class HomeFarm
    {
        public const string Name = "Dunstall Farm";
        private const double BehindTheStackyardMetres = 7;
        private const double Half = 0.5;
        private static readonly SteadingKind Kind = new SteadingKind(YardPlan.Courtyard, BarnWalling.Brick, FarmhouseKind.BrickGabled, true);

        public static List<Steading> Among(IEnumerable<Steading> traced, CanalPound pound)
        {
            return traced.Append(Behind(Farmyard.DunstallOn(pound))).ToList();
        }

        public static Steading Behind(Farmyard yard)
        {
            var towardsTheWater = yard.TowardsTheWater;
            var lengthways = towardsTheWater.RightAngleClockwise;
            var frontMiddle = yard.Centre - towardsTheWater * (Farmyard.HalfWidthMetres + BehindTheStackyardMetres);
            var frontCorner = frontMiddle - lengthways * (Steading.FrontageMetres * Half);
            var plot = new Plot(frontCorner, lengthways, Steading.FrontageMetres, Steading.DepthMetres);
            return new Steading(Name, plot, Kind);
        }
    }
}
