using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class Footboard
    {
        private const double FromTheHeelMetres = 0.25;
        private const double ShortOfTheHeadMetres = 0.05;
        private const double MiddleDownstreamMetres = 0.32;
        private const double BoardMetres = LockMeasures.LocksideMetres + 0.03;
        private const double BracketMetres = LockMeasures.LocksideMetres - 0.02;
        private const double BracketFromEachEndMetres = 0.2;
        private const double BracketReachMetres = 0.46;
        private static readonly Scantling Board = new Scantling(0.28, 0.05);
        private static readonly Scantling Bracket = Scantling.Square(0.05);

        public static void Hang(SurfaceShapes surfaces, GateLeaf leaf)
        {
            var endsAt = leaf.LengthMetres - ShortOfTheHeadMetres;
            var heelEnd = leaf.At(FromTheHeelMetres, MiddleDownstreamMetres, BoardMetres);
            var headEnd = leaf.At(endsAt, MiddleDownstreamMetres, BoardMetres);
            surfaces.Add(Surface.Timber, Baulk.Squared(heelEnd, headEnd, Board));
            Carry(surfaces, leaf, FromTheHeelMetres + BracketFromEachEndMetres);
            Carry(surfaces, leaf, endsAt - BracketFromEachEndMetres);
        }

        private static void Carry(SurfaceShapes surfaces, GateLeaf leaf, double fromTheHeelMetres)
        {
            var atTheGate = leaf.At(fromTheHeelMetres, GateFrame.HalfThicknessMetres, BracketMetres);
            var underTheBoard = leaf.At(fromTheHeelMetres, BracketReachMetres, BracketMetres);
            surfaces.Add(Surface.Iron, Baulk.Squared(atTheGate, underTheBoard, Bracket));
        }
    }
}
