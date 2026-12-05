using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class BottomGates
    {
        private const double MitreAheadMetres = 0.36;
        private const double OnTheCentreLine = 0;
        private const double GateFootMetres = -1;
        private const double BeamBeyondTheHeelMetres = 3.6;
        private const double PaddleFromTheHeelMetres = 0.62;
        private const double PaddleStandsOffMetres = 0.17;
        private const double PaddleMetres = -0.4;
        private const double PinionMetres = LockMeasures.BeamMetres + 0.3;
        private static readonly double[] BarsMetres = { 0.2, 0.7, 1.25, 1.85, LockMeasures.LocksideMetres };

        public static void Shut(SurfaceShapes surfaces, CutFrame cut)
        {
            foreach (var side in Lockside.Both) Hang(surfaces, cut, side);
        }

        private static void Hang(SurfaceShapes surfaces, CutFrame cut, Lockside side)
        {
            var heel = cut.At(LockMeasures.BottomGatesAheadMetres, side.At(LockMeasures.ChamberHalfWidthMetres));
            var mitre = cut.At(LockMeasures.BottomGatesAheadMetres + MitreAheadMetres, OnTheCentreLine);
            var leaf = new GateLeaf(heel, mitre, cut.Astern);
            GateFrame.Build(surfaces, leaf, GateFootMetres, BarsMetres);
            BalanceBeam.Lay(surfaces, leaf, BeamBeyondTheHeelMetres);
            Footboard.Hang(surfaces, leaf);
            PaddleGear.Mount(surfaces, leaf, PaddleFromTheHeelMetres, PaddleStandsOffMetres, new Rise(PaddleMetres, PinionMetres));
        }
    }
}
