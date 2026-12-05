using System;
using ShallowWater.Game.Boat;

namespace ShallowWater.Game.Trapped
{
    public static class LineSurge
    {
        public const double ReachMetres = 60;
        private const double PullPerSpeedSquared = 600;
        private const double DrawLengthMetres = 12;
        private const double GapScaleMetres = 3.5;
        private const double NoWater = 0;
        private const double Whole = 1;
        private const double Half = 0.5;

        public static double PullAlong(BoatMotion moored, BoatMotion passing)
        {
            var speed = passing.SpeedMetresPerSecond;
            var travel = passing.Heading * Math.Sign(speed);
            var away = moored.Position - passing.Position;
            var abeam = Math.Abs(away.Dot(passing.Starboard));
            var pull = PullAt(speed, away.Dot(travel), abeam - BoatSize.BeamMetres);
            return pull * travel.Dot(moored.Heading);
        }

        public static double PullAt(double speed, double aheadMetres, double waterBetweenMetres)
        {
            var strength = PullPerSpeedSquared * speed * speed;
            return -strength * Draw(aheadMetres / DrawLengthMetres) * Nearness(waterBetweenMetres);
        }

        private static double Draw(double lengthsAhead)
        {
            return lengthsAhead * Math.Exp(Half * (Whole - lengthsAhead * lengthsAhead));
        }

        private static double Nearness(double waterBetweenMetres)
        {
            var gaps = Math.Max(NoWater, waterBetweenMetres) / GapScaleMetres;
            return Whole / (Whole + gaps * gaps);
        }
    }
}
