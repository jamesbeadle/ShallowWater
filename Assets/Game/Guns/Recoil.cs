using System;

namespace ShallowWater.Game.Guns
{
    public sealed class Recoil
    {
        private const double Still = 0;
        private const double RiseRadiansPerMetrePerSecond = 0.02;
        private const double RecoveryPerSecond = 14;
        private const double StepSeconds = 0.004;
        private const double Twice = 2;

        private double risingRadiansPerSecond;

        public double RiseRadians { get; private set; }

        public void Kick(double rifleMetresPerSecond)
        {
            var peakRadians = rifleMetresPerSecond * RiseRadiansPerMetrePerSecond;
            risingRadiansPerSecond += peakRadians * RecoveryPerSecond * Math.E;
        }

        public void Work(double seconds)
        {
            var left = seconds;
            while (left > Still)
            {
                var step = Math.Min(StepSeconds, left);
                Recover(step);
                left -= step;
            }
        }

        private void Recover(double seconds)
        {
            var pull = -RecoveryPerSecond * RecoveryPerSecond * RiseRadians - Twice * RecoveryPerSecond * risingRadiansPerSecond;
            risingRadiansPerSecond += pull * seconds;
            RiseRadians += risingRadiansPerSecond * seconds;
        }
    }
}
