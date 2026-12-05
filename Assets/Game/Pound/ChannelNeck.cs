using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Pound
{
    public readonly struct ChannelNeck
    {
        public const double HoleHalfWidthMetres = 2.2;
        private const double StraightBeyondTheBarrelMetres = 2;
        private const double TaperMetres = 14;

        public ChannelNeck(double along, double barrelHalfLengthMetres)
        {
            Along = along;
            BarrelHalfLengthMetres = barrelHalfLengthMetres;
        }

        public double Along { get; }
        public double BarrelHalfLengthMetres { get; }
        public double ReachMetres => BarrelHalfLengthMetres + StraightBeyondTheBarrelMetres + TaperMetres;
        public Span Barrel => Span.Around(Along, BarrelHalfLengthMetres);
        public Span Reach => Span.Around(Along, ReachMetres);

        public double OpeningAt(double along)
        {
            var beyondTheHole = Math.Abs(along - Along) - BarrelHalfLengthMetres - StraightBeyondTheBarrelMetres;
            return Easing.Smooth(beyondTheHole / TaperMetres);
        }

        public double HalfWidthAt(double along)
        {
            return Easing.Between(HoleHalfWidthMetres, PoundLimits.ChannelHalfWidthMetres, OpeningAt(along));
        }
    }
}
