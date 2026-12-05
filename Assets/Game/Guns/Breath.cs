using System;

namespace ShallowWater.Game.Guns
{
    public sealed class Breath
    {
        private const double Full = 1;
        private const double Spent = 0;
        private const double HeldForSeconds = 8;
        private const double RecoveredInSeconds = 4;
        private const double CaughtAgainAtShare = 0.5;
        private const double StrainsBelowShare = 0.4;
        private const double BreathsPerSecond = 0.25;
        private const double FullTurnRadians = 2 * Math.PI;

        private double airShare = Full;
        private double phaseRadians;
        private bool isGasping;

        public bool IsHeld { get; private set; }
        public double HeavingShare => Full - airShare;
        public double StrainShare => Math.Max(Spent, (StrainsBelowShare - airShare) / StrainsBelowShare);
        public double RiseShare { get; private set; }

        public void Work(double seconds, bool isWantedHeld)
        {
            IsHeld = isWantedHeld && !isGasping;
            if (IsHeld) Hold(seconds);
            if (!IsHeld) Breathe(seconds);
        }

        private void Hold(double seconds)
        {
            airShare = Math.Max(Spent, airShare - seconds / HeldForSeconds);
            isGasping = airShare <= Spent;
        }

        private void Breathe(double seconds)
        {
            phaseRadians += seconds * FullTurnRadians * BreathsPerSecond * (Full + HeavingShare);
            RiseShare = Math.Sin(phaseRadians) * (Full + HeavingShare);
            airShare = Math.Min(Full, airShare + seconds / RecoveredInSeconds);
            var hasCaughtIt = airShare >= CaughtAgainAtShare;
            if (hasCaughtIt) isGasping = false;
        }
    }
}
