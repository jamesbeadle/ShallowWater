using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class LockWalls
    {
        public const double EndCourseMetres = 0.45;
        private const double AtTheTail = 0;
        private const double NosedHalfWidthMetres = LockMeasures.ChamberHalfWidthMetres - LockMeasures.CopingNoseMetres;
        private const double QuoinProudMetres = 0.02;
        private const double QuoinWidthMetres = 0.5;
        private const double HeadCourseStartsMetres = LockMeasures.LengthMetres - EndCourseMetres;
        private const double CopingEndsMetres = LockMeasures.ChamberHalfWidthMetres + LockMeasures.CopingWidthMetres;
        private static readonly Span Whole = new Span(AtTheTail, LockMeasures.LengthMetres);
        private static readonly Span BetweenTheEndCourses = new Span(EndCourseMetres, HeadCourseStartsMetres);
        private static readonly Span TailCourse = new Span(AtTheTail - LockMeasures.CopingNoseMetres, EndCourseMetres);
        private static readonly Span HeadCourse = new Span(HeadCourseStartsMetres, LockMeasures.LengthMetres + LockMeasures.CopingNoseMetres);
        private static readonly Span TailQuoin = new Span(AtTheTail - QuoinProudMetres, QuoinWidthMetres);

        public static void Raise(SurfaceShapes surfaces, CutFrame cut, Lockside side)
        {
            var wholeWidth = side.Across(LockMeasures.ChamberHalfWidthMetres, side.EdgeMetres);
            surfaces.AddSolid(Surface.Brickwork, cut.Oblong(Whole, wholeWidth), LockMeasures.FootMetres, LockMeasures.UnderTheCopingMetres);
            var quoin = side.Across(LockMeasures.ChamberHalfWidthMetres - QuoinProudMetres, LockMeasures.ChamberHalfWidthMetres + QuoinWidthMetres);
            surfaces.AddSolid(Surface.Coping, cut.Oblong(TailQuoin, quoin), LockMeasures.FootMetres, LockMeasures.UnderTheCopingMetres);
            var nosedWidth = side.Across(NosedHalfWidthMetres, side.EdgeMetres);
            Cap(surfaces, Surface.Coping, cut.Oblong(TailCourse, nosedWidth), LockMeasures.LocksideMetres);
            Cap(surfaces, Surface.Coping, cut.Oblong(HeadCourse, nosedWidth), LockMeasures.LocksideMetres);
            var chamberEdge = side.Across(NosedHalfWidthMetres, CopingEndsMetres);
            Cap(surfaces, Surface.Coping, cut.Oblong(BetweenTheEndCourses, chamberEdge), LockMeasures.LocksideMetres);
            var paving = side.Across(CopingEndsMetres, side.PavedToMetres);
            Cap(surfaces, Surface.PavedTowpath, cut.Oblong(BetweenTheEndCourses, paving), LockMeasures.PavingMetres);
            if (!side.HasGrass) return;
            var grass = side.Across(side.PavedToMetres, side.EdgeMetres);
            Cap(surfaces, Surface.Grass, cut.Oblong(BetweenTheEndCourses, grass), LockMeasures.PavingMetres);
        }

        private static void Cap(SurfaceShapes surfaces, Surface surface, GroundRing footprint, double topMetres)
        {
            surfaces.AddSolid(surface, footprint, LockMeasures.UnderTheCopingMetres, topMetres);
        }
    }
}
