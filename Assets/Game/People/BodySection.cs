using System;

namespace ShallowWater.Game.People
{
    public readonly struct BodySection
    {
        private const double Level = 0;

        public BodySection(double heightMetres, double frontMetres, double sideMetres, double backMetres)
        {
            HeightMetres = heightMetres;
            FrontMetres = frontMetres;
            SideMetres = sideMetres;
            BackMetres = backMetres;
        }

        public double HeightMetres { get; }
        public double FrontMetres { get; }
        public double SideMetres { get; }
        public double BackMetres { get; }

        public double RadiusTowards(double around)
        {
            var forward = Math.Sin(around);
            var across = Math.Cos(around);
            var depth = forward >= Level ? FrontMetres : BackMetres;
            var isClosed = depth <= Level || SideMetres <= Level;
            if (isClosed) return Level;
            var acrossShare = across / SideMetres;
            var forwardShare = forward / depth;
            return 1 / Math.Sqrt(acrossShare * acrossShare + forwardShare * forwardShare);
        }
    }
}
