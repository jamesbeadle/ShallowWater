using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;

namespace ShallowWater.Game.Steadings
{
    public sealed class YardLayout
    {
        public const double LeftMetres = 30;
        public const double FrontMetres = 15;
        public const double DepthMetres = 18;
        public const double WingDepthMetres = 5.2;
        public const double StableAlongTheFrontMetres = 13;
        public const double GateWidthMetres = 3.6;
        private const double NarrowWidthMetres = 16;
        private const double FullWidthMetres = 20;
        private const double DriveBeyondThePlotMetres = 20;
        private const double Half = 0.5;

        private readonly Plot plot;
        private readonly YardPlan plan;

        public YardLayout(Plot plot, YardPlan plan)
        {
            this.plot = plot;
            this.plan = plan;
        }

        public bool HasAnEastWing => plan != YardPlan.LPlan;
        public bool HasAFrontRange => plan == YardPlan.Courtyard;
        public double WidthMetres => HasAnEastWing ? FullWidthMetres : NarrowWidthMetres;
        public double RightMetres => LeftMetres + WidthMetres;
        public double BackMetres => FrontMetres + DepthMetres;
        public double WallStartsMetres => HasAFrontRange ? LeftMetres + StableAlongTheFrontMetres : LeftMetres;
        public double GateMiddleMetres => (WallStartsMetres + RightMetres) * Half;
        public double GateLeftMetres => GateMiddleMetres - GateWidthMetres * Half;
        public double GateRightMetres => GateMiddleMetres + GateWidthMetres * Half;
        public GroundPoint Middle => plot.At(LeftMetres + WidthMetres * Half, FrontMetres + DepthMetres * Half);
        public GroundRing Floor => plot.Oblong(LeftMetres + WidthMetres * Half, FrontMetres + DepthMetres * Half, WidthMetres * Half, DepthMetres * Half);
        public GroundLine Drive => new GroundLine(new[] { plot.At(GateMiddleMetres, FrontMetres), plot.At(GateMiddleMetres, -DriveBeyondThePlotMetres) });

        public GroundRing DriveBed
        {
            get
            {
                var halfLength = (FrontMetres + DriveBeyondThePlotMetres) * Half;
                return plot.Oblong(GateMiddleMetres, FrontMetres - halfLength, GateWidthMetres * Half, halfLength);
            }
        }
    }
}
