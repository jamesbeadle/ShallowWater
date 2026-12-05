using System;

namespace ShallowWater.Game.Ground
{
    public static class Easing
    {
        private const double None = 0;
        private const double Whole = 1;
        private const double SlopeAtTheMiddle = 3;
        private const double Twice = 2;

        public static double Smooth(double share)
        {
            var within = Math.Clamp(share, None, Whole);
            return within * within * (SlopeAtTheMiddle - Twice * within);
        }

        public static double Between(double from, double to, double share)
        {
            return from + (to - from) * share;
        }
    }
}
