using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class BalanceBeam
    {
        private const double AtTheHeelMetres = 0.32;
        private const double AtTheHeadMetres = 0.22;
        private const double AtTheTailMetres = 0.26;
        private const double WhiteEndMetres = 0.55;
        private const double ShortOfTheHeadMetres = 0.03;
        private const double StrapHalfWidthMetres = 0.035;
        private const double StrapMetres = AtTheHeelMetres + 0.02;
        private const double OnTheLeaf = 0;

        public static void Lay(SurfaceShapes surfaces, GateLeaf leaf, double beyondTheHeelMetres)
        {
            var head = Along(leaf, leaf.LengthMetres - ShortOfTheHeadMetres);
            var heel = Along(leaf, OnTheLeaf);
            var paint = Along(leaf, WhiteEndMetres - beyondTheHeelMetres);
            var tail = Along(leaf, -beyondTheHeelMetres);
            var taper = (AtTheHeelMetres - AtTheTailMetres) * WhiteEndMetres / beyondTheHeelMetres;
            var atThePaint = Scantling.Square(AtTheTailMetres + taper);
            var atTheHeel = Scantling.Square(AtTheHeelMetres);
            surfaces.Add(Surface.Timber, Baulk.Tapered(head, heel, Scantling.Square(AtTheHeadMetres), atTheHeel));
            surfaces.Add(Surface.Timber, Baulk.Tapered(heel, paint, atTheHeel, atThePaint));
            surfaces.Add(Surface.WhiteLead, Baulk.Tapered(paint, tail, atThePaint, Scantling.Square(AtTheTailMetres)));
            var strap = Baulk.Squared(Along(leaf, -StrapHalfWidthMetres), Along(leaf, StrapHalfWidthMetres), Scantling.Square(StrapMetres));
            surfaces.Add(Surface.Iron, strap);
        }

        private static WorldPoint Along(GateLeaf leaf, double fromTheHeelMetres)
        {
            return leaf.At(fromTheHeelMetres, OnTheLeaf, LockMeasures.BeamMetres);
        }
    }
}
