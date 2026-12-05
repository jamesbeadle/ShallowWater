using ShallowWater.Game.Ground;
using ShallowWater.Game.Obstructions;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class LockChamber
    {
        private const double CillStartsMetres = LockMeasures.TopGateAheadMetres - 0.1;
        private const double CillStoneStartsMetres = CillStartsMetres - 0.18;
        private const double CillStoneMetres = LockMeasures.CillMetres + 0.04;
        private const double CillStoneDepthMetres = 0.3;
        private const double OnTheCentreLine = 0;
        private const double PlanksReachMetres = LockMeasures.ChamberHalfWidthMetres + 0.12;
        private const int PlanksAtTheHead = 6;
        private static readonly Span Slot = Span.Around(OnTheCentreLine, LockMeasures.ChamberHalfWidthMetres);

        public static void Fill(SurfaceShapes surfaces, CutFrame cut)
        {
            var cill = cut.Oblong(new Span(CillStartsMetres, LockMeasures.LengthMetres), Slot);
            surfaces.AddSolid(Surface.Brickwork, cill, LockMeasures.FootMetres, LockMeasures.CillMetres);
            var cillStone = cut.Oblong(new Span(CillStoneStartsMetres, CillStartsMetres), Slot);
            surfaces.AddSolid(Surface.Coping, cillStone, CillStoneMetres - CillStoneDepthMetres, CillStoneMetres);
            var heldBack = cut.Oblong(new Span(LockMeasures.TopGateAheadMetres, LockMeasures.HeadPlanksAheadMetres), Slot);
            surfaces.Add(Surface.Water, Extrusion.Roof(heldBack, LockMeasures.UpperWaterMetres));
            var towpathEnd = cut.At(LockMeasures.HeadPlanksAheadMetres, -PlanksReachMetres, LockMeasures.CillMetres);
            var offsideEnd = cut.At(LockMeasures.HeadPlanksAheadMetres, PlanksReachMetres, LockMeasures.CillMetres);
            StopPlank.Stack(surfaces, towpathEnd, offsideEnd, PlanksAtTheHead);
        }
    }
}
