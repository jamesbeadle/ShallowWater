using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public static class InnNameBoard
    {
        private const double FootAboveTheGroundMetres = 3.08;
        private const double ThicknessMetres = 0.04;
        private const double FlushWithTheWall = 0;
        private const double Half = 0.5;

        public static void Fix(SurfaceShapes surfaces, Run inn, PaintedBoard painting)
        {
            var plot = inn.Plot;
            var front = plot.Front(inn.Storeys);
            var left = (inn.LengthMetres - painting.WidthMetres) * Half;
            var right = left + painting.WidthMetres;
            var foot = inn.FootMetres + FootAboveTheGroundMetres;
            var rise = new Rise(foot, foot + painting.HeightMetres);
            surfaces.AddBlock(Surface.SignBoard, front.Slab(left, right, FlushWithTheWall, ThicknessMetres), rise.FootMetres, rise.TopMetres);
            var span = front.Between(left, right);
            var raised = span.Raised(rise);
            BoardPainting.Paint(surfaces, raised.Inset(-ThicknessMetres), painting);
        }
    }
}
