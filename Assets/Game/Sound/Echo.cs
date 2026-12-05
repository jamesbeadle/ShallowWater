using System;

namespace ShallowWater.Game.Sound
{
    public readonly struct Echo
    {
        private const double NotYetBack = 0;

        private readonly double delaySeconds;
        private readonly double share;
        private readonly double decayPerSecond;

        public Echo(double delaySeconds, double share, double decayPerSecond)
        {
            this.delaySeconds = delaySeconds;
            this.share = share;
            this.decayPerSecond = decayPerSecond;
        }

        public double At(double time, double noise)
        {
            var sinceItCameBack = time - delaySeconds;
            if (sinceItCameBack < NotYetBack) return NotYetBack;
            return noise * share * Math.Exp(-sinceItCameBack * decayPerSecond);
        }
    }
}
