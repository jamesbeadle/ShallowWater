using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class RangeRoof
    {
        private const double VergeMetres = 0.12;
        private const double SeenFromBeyondTheGableMetres = 1;

        public static void Lay(SurfaceShapes surfaces, FarmRange range)
        {
            var plot = range.Plot;
            var pitch = range.Pitch;
            var soffit = pitch.Lowered(RoofForm.SoffitBelowTheSlatesMetres);
            var from = -VergeMetres;
            var to = range.LengthMetres + VergeMetres;
            foreach (var side in RoofForm.Sides)
            {
                surfaces.Add(range.Roof, GabledRoof.Slope(plot, pitch, side, from, to, true));
                surfaces.Add(Surface.Timber, GabledRoof.Slope(plot, soffit, side, from, to, false));
                RoofEdges.AddFascia(surfaces, plot, pitch, side, from, to);
                RoofEdges.AddVergeBoard(surfaces, plot, pitch, side, from, RoofEdges.PlainVergeMetres, -SeenFromBeyondTheGableMetres);
                RoofEdges.AddVergeBoard(surfaces, plot, pitch, side, to, RoofEdges.PlainVergeMetres, SeenFromBeyondTheGableMetres);
            }
            var middle = pitch.HalfSpanMetres;
            var ridge = pitch.RidgeMetres;
            RidgeTiles.Lay(surfaces, plot.Point(from, middle, ridge), plot.Point(to, middle, ridge), plot.Backwards);
        }
    }
}
