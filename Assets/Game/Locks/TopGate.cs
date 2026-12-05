using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class TopGate
    {
        private const double GateFootMetres = LockMeasures.CillMetres - 0.1;
        private const double BeamBeyondTheHeelMetres = 3.9;
        private const double PaddlesAheadMetres = 24.2;
        private const double PaddlesFromTheCentreMetres = 1.85;
        private const double PaddlePostHalfWidthMetres = 0.1;
        private const double PaddlePostMetres = LockMeasures.PavingMetres + 1.1;
        private const double PinionMetres = LockMeasures.PavingMetres + 0.95;
        private const double OnThePost = 0;
        private static readonly double[] BarsMetres = { 1.15, 1.8, LockMeasures.LocksideMetres };

        public static void Shut(SurfaceShapes surfaces, CutFrame cut)
        {
            var heelSide = Lockside.Towpath;
            var headSide = Lockside.Offside;
            var heel = cut.At(LockMeasures.TopGateAheadMetres, heelSide.At(LockMeasures.ChamberHalfWidthMetres));
            var head = cut.At(LockMeasures.TopGateAheadMetres, headSide.At(LockMeasures.ChamberHalfWidthMetres));
            var leaf = new GateLeaf(heel, head, cut.Astern);
            GateFrame.Build(surfaces, leaf, GateFootMetres, BarsMetres);
            BalanceBeam.Lay(surfaces, leaf, BeamBeyondTheHeelMetres);
            foreach (var side in Lockside.Both) StandAGroundPaddle(surfaces, cut, side);
        }

        private static void StandAGroundPaddle(SurfaceShapes surfaces, CutFrame cut, Lockside side)
        {
            var foot = cut.At(PaddlesAheadMetres, side.At(PaddlesFromTheCentreMetres));
            var outwards = cut.At(PaddlesAheadMetres, side.At(side.EdgeMetres));
            var post = new GateLeaf(foot, outwards, cut.Astern);
            var square = Span.Around(OnThePost, PaddlePostHalfWidthMetres);
            surfaces.AddSolid(Surface.Timber, post.Slab(square, square), LockMeasures.PavingMetres, PaddlePostMetres);
            PaddleGear.Mount(surfaces, post, OnThePost, PaddlePostHalfWidthMetres, new Rise(LockMeasures.PavingMetres, PinionMetres));
        }
    }
}
