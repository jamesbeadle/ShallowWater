using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class LockBatter
    {
        public const double FootMetres = Heights.BankTopMetres - 0.02;
        private const double AtTheTail = 0;
        private const double SeenFromBeyondMetres = 10;
        private const double Half = 0.5;

        public static void Slope(SurfaceShapes surfaces, CutFrame cut, Lockside side)
        {
            var edge = side.At(side.EdgeMetres);
            var foot = side.At(side.BatterFootMetres);
            var corners = new[]
            {
                cut.At(AtTheTail, edge, LockMeasures.PavingMetres), cut.At(LockMeasures.LengthMetres, edge, LockMeasures.PavingMetres),
                cut.At(LockMeasures.LengthMetres, foot, FootMetres), cut.At(AtTheTail, foot, FootMetres),
            };
            var beyond = side.At(side.BatterFootMetres + SeenFromBeyondMetres);
            var seenFrom = cut.At(LockMeasures.LengthMetres * Half, beyond, LockMeasures.LocksideMetres + SeenFromBeyondMetres);
            var batter = new Shape();
            Facet.Add(batter, corners, seenFrom);
            surfaces.Add(Surface.Grass, batter);
        }
    }
}
