using System;

namespace ShallowWater.Game.Sound
{
    public readonly struct Knock
    {
        private const double NotYetStruck = 0;
        private const double FullTurnRadians = 2 * Math.PI;

        private readonly double atSeconds;
        private readonly double ringHertz;
        private readonly double decayPerSecond;
        private readonly double noiseShare;

        public Knock(double atSeconds, double ringHertz, double decayPerSecond, double noiseShare)
        {
            this.atSeconds = atSeconds;
            this.ringHertz = ringHertz;
            this.decayPerSecond = decayPerSecond;
            this.noiseShare = noiseShare;
        }

        public double At(double time, double noise)
        {
            var since = time - atSeconds;
            if (since < NotYetStruck) return NotYetStruck;
            var ring = Math.Sin(FullTurnRadians * ringHertz * since);
            return (ring + noise * noiseShare) * Math.Exp(-since * decayPerSecond);
        }
    }
}
