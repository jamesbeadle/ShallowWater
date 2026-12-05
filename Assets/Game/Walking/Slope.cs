using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Walking
{
    public static class Slope
    {
        private const double ReachMetres = 0.4;
        private const double BothWays = 2;
        private const double ClimbCost = 3;
        private const double SteepDescentCost = 1.5;
        private const double EasyDescentGrade = 0.12;
        private const double Level = 0;
        private const double Whole = 1;

        public static double Along(Land land, GroundPoint place, double bearing)
        {
            var reach = GroundPoint.Facing(bearing) * ReachMetres;
            var rise = land.HeightAt(place + reach) - land.HeightAt(place - reach);
            return rise / (ReachMetres * BothWays);
        }

        public static double PaceShare(double grade)
        {
            var climb = Math.Max(Level, grade);
            var steepDescent = Math.Max(Level, -grade - EasyDescentGrade);
            return Whole / (Whole + ClimbCost * climb + SteepDescentCost * steepDescent);
        }
    }
}
