using System;
using ShallowWater.Game.Boat;

namespace ShallowWater.Game.Trapped
{
    public static class HullPlan
    {
        private const double StraightOut = 0;

        public static bool IsOver(HullPoint point)
        {
            return SparrowTop.IsOver(point);
        }

        public static double NearerSideOf(HullPoint point)
        {
            return point.ToStarboard < BoatSides.Amidships ? BoatSides.Port : BoatSides.Starboard;
        }

        public static HullPoint WayOut(HullPoint inside, double side)
        {
            var throughTheSide = Hull.HalfBeamAt(inside.Ahead) - side * inside.ToStarboard;
            var throughTheEnd = BoatSize.HalfLengthMetres - Math.Abs(inside.Ahead);
            var isNearerTheSide = throughTheSide <= throughTheEnd;
            if (isNearerTheSide) return new HullPoint(StraightOut, side * throughTheSide);
            return new HullPoint(Math.Sign(inside.Ahead) * throughTheEnd, StraightOut);
        }
    }
}
