using System;
using ShallowWater.Game.Boat;

namespace ShallowWater.Game.Trapped
{
    public sealed class SurgeOnTheLines
    {
        private const double SwingPeriodSeconds = 5;
        private const double DampingShare = 0.22;
        private const double SnubRebound = 0.25;
        private const double StillMetres = 0.002;
        private const double StillMetresPerSecond = 0.002;
        private const double LongestStepSeconds = 0.05;
        private const double SwingsPerSecond = 2 * Math.PI / SwingPeriodSeconds;
        private const double Stiffness = BoatMass.AheadKilograms * SwingsPerSecond * SwingsPerSecond;
        private const double Damping = 2 * DampingShare * BoatMass.AheadKilograms * SwingsPerSecond;

        private readonly double slackMetres;

        public SurgeOnTheLines(double slackMetres)
        {
            this.slackMetres = slackMetres;
        }

        public double Metres { get; private set; }
        public double MetresPerSecond { get; private set; }
        public bool IsStill => Math.Abs(Metres) < StillMetres && Math.Abs(MetresPerSecond) < StillMetresPerSecond;

        public void Advance(double seconds, double pullNewtons)
        {
            var steps = (int)Math.Ceiling(seconds / LongestStepSeconds);
            for (var step = 0; step < steps; step++) Step(seconds / steps, pullNewtons);
        }

        public void Knock(double metresPerSecond)
        {
            var isHarder = Math.Abs(metresPerSecond) > Math.Abs(MetresPerSecond);
            if (isHarder) MetresPerSecond = metresPerSecond;
        }

        private void Step(double seconds, double pullNewtons)
        {
            var push = pullNewtons - Stiffness * Metres - Damping * MetresPerSecond;
            MetresPerSecond += push / BoatMass.AheadKilograms * seconds;
            Metres += MetresPerSecond * seconds;
            var isOnTheLine = Math.Abs(Metres) > slackMetres;
            if (isOnTheLine) ComeUpOnTheLine();
        }

        private void ComeUpOnTheLine()
        {
            var isStillPulling = Math.Sign(MetresPerSecond) == Math.Sign(Metres);
            Metres = Math.Sign(Metres) * slackMetres;
            if (isStillPulling) MetresPerSecond *= -SnubRebound;
        }
    }
}
