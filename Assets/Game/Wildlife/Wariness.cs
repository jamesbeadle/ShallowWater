using System;

namespace ShallowWater.Game.Wildlife
{
    public sealed class Wariness
    {
        private const double Easy = 0;
        private const double Wild = 1;
        private const double WarierWithEachShot = 0.34;
        private const double ForgottenInSeconds = 90;
        private const double SlowestToStartSeconds = 0.45;

        public double Share { get; private set; } = Easy;

        public void Alarm()
        {
            Share = Math.Min(Wild, Share + WarierWithEachShot);
        }

        public void Ease(double seconds)
        {
            Share = Math.Max(Easy, Share - seconds / ForgottenInSeconds);
        }

        public double StartSeconds(Random random)
        {
            return random.NextDouble() * SlowestToStartSeconds * (Wild - Share);
        }
    }
}
