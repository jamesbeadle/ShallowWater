using System;
using ShallowWater.Game.Walking;

namespace ShallowWater.Game.People
{
    public static class Carriage
    {
        private const double GravityMetresPerSecondSquared = 9.81;
        private const double SurgeLeanShare = 0.45;
        private const double SurgeLeanAtMostRadians = 0.2;
        private const double SlopeLeanShare = 0.5;
        private const double SteepestFootedGrade = 0.6;
        private const double LooksAheadSeconds = 0.12;
        private const double LooksRoundAtMostRadians = 0.4;
        private const double HeadSteadyShare = 0.7;
        private const double BlownBreathRadians = 0.045;
        private const double BlownBreathSeconds = 1.3;
        private const double FullTurnRadians = 2 * Math.PI;
        private const double Level = 0;

        public static double FootedGrade(Travel travel)
        {
            return Math.Clamp(travel.Grade, -SteepestFootedGrade, SteepestFootedGrade);
        }

        public static FigurePose On(FigurePose body, Travel travel, double seconds)
        {
            var surge = Math.Atan2(travel.SurgeMetresPerSecondSquared, GravityMetresPerSecondSquared) * SurgeLeanShare;
            var intoTheSlope = Math.Atan(FootedGrade(travel)) * SlopeLeanShare;
            var lean = Math.Clamp(surge, -SurgeLeanAtMostRadians, SurgeLeanAtMostRadians) + intoTheSlope;
            var breath = BlownBreathRadians * travel.Wind * Math.Sin(seconds / BlownBreathSeconds * FullTurnRadians);
            var look = Math.Clamp(travel.TurnRadiansPerSecond * LooksAheadSeconds, -LooksRoundAtMostRadians, LooksRoundAtMostRadians);
            var chest = body.Of(FigurePart.Chest) + new JointAngles(lean + breath, Level, Level);
            var head = body.Of(FigurePart.Head) + new JointAngles(-(lean + breath) * HeadSteadyShare, Level, look);
            return body.With(FigurePart.Chest, chest).With(FigurePart.Head, head);
        }
    }
}
