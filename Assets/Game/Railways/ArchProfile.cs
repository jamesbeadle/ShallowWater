using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public readonly struct ArchProfile
    {
        private const int Steps = 16;
        private const double JambAtLeastMetres = 2;
        private const double Half = 0.5;

        private readonly Span span;
        private readonly double riseMetres;

        private ArchProfile(Span span, double crownMetres, double riseMetres)
        {
            this.span = span;
            CrownMetres = crownMetres;
            this.riseMetres = riseMetres;
        }

        public double CrownMetres { get; }
        public double SpringMetres => CrownMetres - riseMetres;
        public bool IsFlat => riseMetres <= 0;
        private double HalfSpanMetres => span.Length * Half;
        private double RadiusMetres => (HalfSpanMetres * HalfSpanMetres + riseMetres * riseMetres) / (2 * riseMetres);
        private double CentreMetres => CrownMetres - RadiusMetres;

        public static ArchProfile Turned(Span span, double crownMetres, double footMetres, double steepestRiseShare)
        {
            var room = crownMetres - footMetres - JambAtLeastMetres;
            var rise = Math.Max(0, Math.Min(span.Length * steepestRiseShare, room));
            return new ArchProfile(span, crownMetres, rise);
        }

        public IReadOnlyList<ArchPoint> Soffit()
        {
            return Ring(0);
        }

        public IReadOnlyList<ArchPoint> Ring(double depthMetres)
        {
            var profile = this;
            return Enumerable.Range(0, Steps + 1).Select(step => profile.PointAt((double)step / Steps, depthMetres)).ToList();
        }

        private ArchPoint PointAt(double share, double depthMetres)
        {
            var along = span.From + span.Length * share;
            if (IsFlat) return new ArchPoint(along, CrownMetres + depthMetres);
            var fromTheMiddle = along - span.Middle;
            var aboveTheCentre = Math.Sqrt(RadiusMetres * RadiusMetres - fromTheMiddle * fromTheMiddle);
            var outwards = (RadiusMetres + depthMetres) / RadiusMetres;
            return new ArchPoint(span.Middle + fromTheMiddle * outwards, CentreMetres + aboveTheCentre * outwards);
        }
    }
}
