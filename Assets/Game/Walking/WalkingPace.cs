using System;

namespace ShallowWater.Game.Walking
{
    public static class WalkingPace
    {
        public const double WalkMetresPerSecond = 1.5;
        public const double RunMetresPerSecond = 4.5;
        public const double TurnPerSecond = 8;
        public const double TurnAtMostRadiansPerSecond = 5.5;
        public const double SurgeEasePerSecond = 6;
        public const double BodyRadiusMetres = 0.3;
        public const double StandingStillMetresPerSecond = 0.1;
        private const double Walking = 0;
        private const double Running = 1;

        public static double RunShare(double speedMetresPerSecond)
        {
            var share = (speedMetresPerSecond - WalkMetresPerSecond) / (RunMetresPerSecond - WalkMetresPerSecond);
            return Math.Clamp(share, Walking, Running);
        }
    }
}
