using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class PaddleGear
    {
        private const double StandHalfWidthMetres = 0.1;
        private const double StandDepthMetres = 0.12;
        private const double StandBelowThePinionMetres = 0.18;
        private const double StandAboveThePinionMetres = 0.2;
        private const double RackHalfWidthMetres = 0.03;
        private const double RackThicknessMetres = 0.035;
        private const double RackAboveThePinionMetres = 0.32;
        private const double RodHalfWidthMetres = 0.02;
        private const double SpindleMetres = 0.04;
        private const double SpindleReachMetres = 0.16;
        private const double Half = 0.5;

        public static void Mount(SurfaceShapes surfaces, GateLeaf on, double fromTheHeelMetres, double upstreamFaceMetres, Rise rod)
        {
            var pinion = rod.TopMetres;
            var standFoot = pinion - StandBelowThePinionMetres;
            var behindTheStand = -upstreamFaceMetres - StandDepthMetres;
            var stand = on.Slab(Span.Around(fromTheHeelMetres, StandHalfWidthMetres), new Span(behindTheStand, -upstreamFaceMetres));
            surfaces.AddBlock(Surface.Iron, stand, standFoot, pinion + StandAboveThePinionMetres);
            var rackDepth = new Span(behindTheStand - RackThicknessMetres, behindTheStand);
            var rack = on.Slab(Span.Around(fromTheHeelMetres, RackHalfWidthMetres), rackDepth);
            surfaces.AddBlock(Surface.Iron, rack, standFoot, pinion + RackAboveThePinionMetres);
            var run = on.Slab(Span.Around(fromTheHeelMetres, RodHalfWidthMetres), Span.Around(rackDepth.Middle, RodHalfWidthMetres));
            surfaces.AddSolid(Surface.Iron, run, rod.FootMetres, standFoot);
            var throughTheStand = -upstreamFaceMetres - StandDepthMetres * Half;
            var squareEnd = on.At(fromTheHeelMetres - StandHalfWidthMetres - SpindleReachMetres, throughTheStand, pinion);
            var farEnd = on.At(fromTheHeelMetres + StandHalfWidthMetres, throughTheStand, pinion);
            surfaces.Add(Surface.Iron, Baulk.Squared(squareEnd, farEnd, Scantling.Square(SpindleMetres)));
        }
    }
}
