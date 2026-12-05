using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Obstructions
{
    public static class StopNarrows
    {
        private const double HalfWidthMetres = 1.25;
        private const double LengthMetres = 3;
        private const double IntoEachBankMetres = 0.6;
        private const double FootMetres = -1.1;
        private const double CopingMetres = Heights.BankTopMetres + 0.03;
        private const double CopingDepthMetres = 0.15;
        private const double PlanksBehindTheFaceMetres = 0.35;
        private const double PlanksReachMetres = HalfWidthMetres + 0.15;
        private const double LowestPlankMetres = -1;
        private const int PlanksDropped = 5;
        private const int PlanksSpare = 2;
        private const double SparePlanksFromTheCentreMetres = 3.4;
        private const double BearerMetres = 0.08;
        private const double BearersMetres = CopingMetres + BearerMetres / 2;
        private const double SparePlanksMetres = CopingMetres + BearerMetres;
        private const double BearerHalfLengthMetres = 0.3;
        private static readonly Span Abutment = new Span(-LengthMetres, 0);
        private static readonly Span SparePlanks = new Span(-2.8, -0.2);
        private static readonly double[] Bearers = { -2.3, -0.7 };
        private static readonly double[] Sides = { PoundLimits.TowpathSide, -PoundLimits.TowpathSide };

        public static SurfaceShapes Planked(CanalPound pound)
        {
            var cut = CutFrame.Across(pound, pound.PlanksAlong);
            var surfaces = new SurfaceShapes();
            foreach (var side in Sides) Abut(surfaces, cut, new Span(side * HalfWidthMetres, side * (pound.HalfWidth + IntoEachBankMetres)));
            var towpathEnd = cut.At(-PlanksBehindTheFaceMetres, -PlanksReachMetres, LowestPlankMetres);
            var offsideEnd = cut.At(-PlanksBehindTheFaceMetres, PlanksReachMetres, LowestPlankMetres);
            StopPlank.Stack(surfaces, towpathEnd, offsideEnd, PlanksDropped);
            LeaveSparePlanks(surfaces, cut);
            return surfaces;
        }

        private static void Abut(SurfaceShapes surfaces, CutFrame cut, Span across)
        {
            var abutment = cut.Oblong(Abutment, across);
            surfaces.AddSolid(Surface.Brickwork, abutment, FootMetres, CopingMetres - CopingDepthMetres);
            surfaces.AddSolid(Surface.Coping, abutment, CopingMetres - CopingDepthMetres, CopingMetres);
        }

        private static void LeaveSparePlanks(SurfaceShapes surfaces, CutFrame cut)
        {
            var across = PoundLimits.TowpathSide * SparePlanksFromTheCentreMetres;
            foreach (var ahead in Bearers)
            {
                var nearEnd = cut.At(ahead, across - BearerHalfLengthMetres, BearersMetres);
                var farEnd = cut.At(ahead, across + BearerHalfLengthMetres, BearersMetres);
                surfaces.Add(Surface.Timber, Baulk.Squared(nearEnd, farEnd, Scantling.Square(BearerMetres)));
            }
            StopPlank.Stack(surfaces, cut.At(SparePlanks.From, across, SparePlanksMetres), cut.At(SparePlanks.To, across, SparePlanksMetres), PlanksSpare);
        }
    }
}
