using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public readonly struct Crossing
    {
        private const double RoomBesideMetres = 1;

        public Crossing(double along, double skew, double halfAlongMetres, CrosserKind kind)
        {
            Along = along;
            Skew = skew;
            HalfAlongMetres = halfAlongMetres;
            Kind = kind;
        }

        public double Along { get; }
        public double Skew { get; }
        public double HalfAlongMetres { get; }
        public CrosserKind Kind { get; }
        public Span Reach => Span.Around(Along, HalfAlongMetres);
        public bool IsARoad => Kind == CrosserKind.Road;

        public static Crossing Where(Crosser crosser, GroundPoint heading, GroundPoint rails, double along)
        {
            var alongTheRails = heading.Dot(rails);
            var acrossTheRails = heading.Dot(rails.RightAngleClockwise);
            var halfAlong = (crosser.HalfWidthMetres + RoomBesideMetres) / Math.Abs(acrossTheRails);
            return new Crossing(along, alongTheRails / acrossTheRails, halfAlong, crosser.Kind);
        }
    }
}
