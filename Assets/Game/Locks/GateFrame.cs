using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class GateFrame
    {
        public const double HalfThicknessMetres = 0.1;
        private const double HeelPostHalfWidthMetres = 0.13;
        private const double HeadPostWidthMetres = 0.2;
        private const double SheetingMetres = 0.07;
        private const double BoardWidthMetres = 0.19;
        private const double EveryOtherBoardStandsProudMetres = 0.006;
        private const double BarHalfDepthMetres = 0.09;
        private const double PlankingTopMetres = LockMeasures.LocksideMetres + 0.1;
        private const double OnTheLeaf = 0;
        private const int EveryOther = 2;
        private static readonly Span Thickness = Span.Around(OnTheLeaf, HalfThicknessMetres);

        public static void Build(SurfaceShapes surfaces, GateLeaf leaf, double footMetres, IReadOnlyList<double> barsMetres)
        {
            var heelPost = leaf.Slab(Span.Around(OnTheLeaf, HeelPostHalfWidthMetres), Span.Around(OnTheLeaf, HeelPostHalfWidthMetres));
            var headPost = leaf.Slab(new Span(leaf.LengthMetres - HeadPostWidthMetres, leaf.LengthMetres), Thickness);
            surfaces.AddSolid(Surface.Timber, heelPost, footMetres, LockMeasures.BeamMetres);
            surfaces.AddSolid(Surface.Timber, headPost, footMetres, LockMeasures.BeamMetres);
            var betweenThePosts = new Span(HeelPostHalfWidthMetres, leaf.LengthMetres - HeadPostWidthMetres);
            Sheet(surfaces, leaf, betweenThePosts, footMetres);
            var proudOfTheSheeting = new Span(SheetingMetres - HalfThicknessMetres, HalfThicknessMetres);
            var bar = leaf.Slab(betweenThePosts, proudOfTheSheeting);
            foreach (var height in barsMetres) surfaces.AddBlock(Surface.Timber, bar, height - BarHalfDepthMetres, height + BarHalfDepthMetres);
        }

        private static void Sheet(SurfaceShapes surfaces, GateLeaf leaf, Span betweenThePosts, double footMetres)
        {
            var boards = betweenThePosts.Pieces(BoardWidthMetres).ToList();
            for (var board = 0; board < boards.Count; board++)
            {
                var proud = board % EveryOther * EveryOtherBoardStandsProudMetres;
                var thickness = new Span(-HalfThicknessMetres, SheetingMetres - HalfThicknessMetres + proud);
                surfaces.AddSolid(Surface.Timber, leaf.Slab(boards[board], thickness), footMetres, PlankingTopMetres);
            }
        }
    }
}
