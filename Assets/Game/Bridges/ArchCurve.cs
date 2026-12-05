using System;
using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Bridges
{
    public static class ArchCurve
    {
        public const int Segments = 24;
        private const int FirstStep = 0;
        private const double AtTheSoffit = 0;
        private const double Twice = 2;
        private const double HalfSpan = BridgeForm.HalfSpanMetres;
        private const double Rise = BridgeForm.RiseMetres;
        private const double RadiusMetres = (HalfSpan * HalfSpan + Rise * Rise) / (Twice * Rise);
        private const double CentreMetres = BridgeForm.SpringingMetres + Rise - RadiusMetres;
        private static readonly double HalfAngle = Math.Asin(HalfSpan / RadiusMetres);

        public static IReadOnlyList<ArchPoint> Soffit => Ring(AtTheSoffit);
        public static IReadOnlyList<ArchPoint> Extrados => Ring(BridgeForm.RingDepthMetres);
        public static double LengthMetres => Twice * HalfAngle * RadiusMetres;
        public static double ExtradosHalfSpanMetres => (RadiusMetres + BridgeForm.RingDepthMetres) * Math.Sin(HalfAngle);

        public static double SoffitAt(double fromTheCrownMetres)
        {
            var within = Math.Clamp(fromTheCrownMetres, -HalfSpan, HalfSpan);
            return CentreMetres + Math.Sqrt(RadiusMetres * RadiusMetres - within * within);
        }

        private static IReadOnlyList<ArchPoint> Ring(double depthMetres)
        {
            return Enumerable.Range(FirstStep, Segments + 1).Select(step => At(step, depthMetres)).ToList();
        }

        private static ArchPoint At(int step, double depthMetres)
        {
            var angle = -HalfAngle + Twice * HalfAngle * step / Segments;
            var reach = RadiusMetres + depthMetres;
            var alongTheArc = RadiusMetres * (angle + HalfAngle);
            return new ArchPoint(reach * Math.Sin(angle), CentreMetres + reach * Math.Cos(angle), alongTheArc);
        }
    }
}
