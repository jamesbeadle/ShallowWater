using System;

namespace ShallowWater.Game.Walking
{
    public sealed class Footing
    {
        private const double SettlePerSecond = 14;
        private const double AtOnce = 1;

        public double HeightMetres { get; private set; }

        public void StandOn(double groundMetres)
        {
            HeightMetres = groundMetres;
        }

        public void Settle(double seconds, double groundMetres)
        {
            var settled = Math.Min(AtOnce, SettlePerSecond * seconds);
            HeightMetres += (groundMetres - HeightMetres) * settled;
        }
    }
}
