using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class WingWall
    {
        public const double AtTheTailMetres = LockWalls.EndCourseMetres * Half;
        public const double AtTheHeadMetres = LockMeasures.LengthMetres - AtTheTailMetres;
        private const double BeyondTheBatterMetres = 0.3;
        private const double EndsAboveTheBankMetres = 0.35;
        private const double CopingWidthMetres = 0.55;
        private const double Half = 0.5;

        public static void Rake(SurfaceShapes surfaces, CutFrame cut, Lockside side, double aheadMetres)
        {
            var from = side.At(side.EdgeMetres);
            var to = side.At(side.BatterFootMetres + BeyondTheBatterMetres);
            var lowTop = Heights.BankTopMetres + EndsAboveTheBankMetres;
            var tall = Standing(LockMeasures.UnderTheCopingMetres);
            var low = Standing(lowTop);
            var brickwork = Baulk.Tapered(cut.At(aheadMetres, from, tall.Middle), cut.At(aheadMetres, to, low.Middle), Section(tall), Section(low));
            surfaces.Add(Surface.Brickwork, brickwork);
            var coping = new Scantling(CopingWidthMetres, LockMeasures.CopingDepthMetres);
            var highCoping = LockMeasures.UnderTheCopingMetres + LockMeasures.CopingDepthMetres * Half;
            var lowCoping = lowTop + LockMeasures.CopingDepthMetres * Half;
            surfaces.Add(Surface.Coping, Baulk.Squared(cut.At(aheadMetres, from, highCoping), cut.At(aheadMetres, to, lowCoping), coping));
        }

        private static Span Standing(double topMetres)
        {
            return new Span(Heights.WaterMetres, topMetres);
        }

        private static Scantling Section(Span standing)
        {
            return new Scantling(LockWalls.EndCourseMetres, standing.Length);
        }
    }
}
