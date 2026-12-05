using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Tests
{
    public static class Homestead
    {
        public const double BarnLengthMetres = 30.4;
        private const string Name = "Home Farm";
        private static readonly GroundPoint Corner = new GroundPoint(0, 0);
        private static readonly GroundPoint HeadingEast = new GroundPoint(1, 0);

        public static Plot BarnPlot => new Plot(Corner, HeadingEast, BarnLengthMetres, ThreshingBarn.DepthMetres);
        public static Plot RickyardPlot => new Plot(Corner, HeadingEast, DutchBarn.LengthMetres, DutchBarn.SpanMetres);

        public static Steading Ranged(YardPlan yard)
        {
            var plot = new Plot(Corner, HeadingEast, Steading.FrontageMetres, Steading.DepthMetres);
            return new Steading(Name, plot, new SteadingKind(yard, BarnWalling.Brick, FarmhouseKind.BrickGabled, true));
        }

        public static SurfaceShapes Barn(BarnWalling walling)
        {
            var surfaces = new SurfaceShapes();
            ThreshingBarn.Raise(surfaces, BarnPlot, walling);
            return surfaces;
        }

        public static SurfaceShapes DutchBarnRaised()
        {
            var surfaces = new SurfaceShapes();
            DutchBarn.Raise(surfaces, RickyardPlot);
            return surfaces;
        }

        public static List<GroundPoint> FootingCorners(Steading steading)
        {
            return SteadingFootings.Of(steading).SelectMany(footing => footing.Corners).ToList();
        }
    }
}
