using System;

namespace ShallowWater.Game.Rivers
{
    public sealed class Arch
    {
        private const double Half = 0.5;
        private const double Twice = 2;
        private const double QuarterTurnRadians = Math.PI * Half;

        private readonly double radiusMetres;
        private readonly double halfAngle;
        private readonly double centreUp;

        public Arch(double centreAlong, double spanMetres, double springingUp, double riseMetres)
        {
            var halfSpan = spanMetres * Half;
            CentreAlong = centreAlong;
            SpringingUp = springingUp;
            radiusMetres = (halfSpan * halfSpan + riseMetres * riseMetres) / (Twice * riseMetres);
            halfAngle = Math.Asin(halfSpan / radiusMetres);
            centreUp = springingUp + riseMetres - radiusMetres;
        }

        public double CentreAlong { get; }
        public double SpringingUp { get; }
        public double CrownUp => centreUp + radiusMetres;

        public (double along, double up) Point(double fraction, double beyondTheSoffitMetres)
        {
            var angle = QuarterTurnRadians + halfAngle * (1 - Twice * fraction);
            var radius = radiusMetres + beyondTheSoffitMetres;
            return (CentreAlong + radius * Math.Cos(angle), centreUp + radius * Math.Sin(angle));
        }

        public double LengthAt(double fraction, double beyondTheSoffitMetres)
        {
            return (radiusMetres + beyondTheSoffitMetres) * halfAngle * Twice * fraction;
        }
    }
}
