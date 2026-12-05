using ShallowWater.Game.Fields;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public sealed class OpenShed
    {
        public static readonly OpenShed ShelterShed = new OpenShed(new Fabric(2.3, 0.8, Surface.Wall, Surface.RoofTiles), 3.0);
        public static readonly OpenShed CartShed = new OpenShed(new Fabric(2.7, 0.8, Surface.Wall, Surface.RoofTiles), 3.1);

        private const double PostSideMetres = 0.18;
        private const double PierProudMetres = 0.02;
        private const int FirstPostInsideTheEnd = 1;
        private const double Half = 0.5;
        private static readonly Measure Bressumer = new Measure(0.22, 0.18);

        private readonly Fabric fabric;
        private readonly double aboutABayMetres;

        private OpenShed(Fabric fabric, double aboutABayMetres)
        {
            this.fabric = fabric;
            this.aboutABayMetres = aboutABayMetres;
        }

        public void Raise(SurfaceShapes surfaces, Plot plot)
        {
            var range = new FarmRange(plot, fabric);
            RangeWalls.Pierce(surfaces, range, plot.Back(range.Storey), RangeWalls.Unbroken);
            RangeWalls.RaiseEnds(surfaces, range);
            RangeWalls.LineTheInside(surfaces, range);
            RaiseTheOpenFront(surfaces, range);
            RangeRoof.Lay(surfaces, range);
        }

        public Bays BaysAlong(double lengthMetres)
        {
            return Bays.Along(lengthMetres, aboutABayMetres);
        }

        private void RaiseTheOpenFront(SurfaceShapes surfaces, FarmRange range)
        {
            var plot = range.Plot;
            var length = range.LengthMetres;
            var bays = BaysAlong(length);
            var inside = PostSideMetres * Half;
            for (var post = FirstPostInsideTheEnd; post < bays.Count; post++)
            {
                Timbers.AddPost(surfaces, plot.At(bays.StartOf(post), inside), plot.Lengthways, PostSideMetres, fabric.EavesMetres);
            }
            Timbers.AddRail(surfaces, plot.At(0, inside), plot.At(length, inside), Bressumer, fabric.EavesMetres - Bressumer.LengthMetres * Half);
            Pier(surfaces, range, 0);
            Pier(surfaces, range, length - RangeWalls.ThicknessMetres);
        }

        private static void Pier(SurfaceShapes surfaces, FarmRange range, double along)
        {
            var plot = range.Plot;
            var front = plot.Front(range.Storey);
            var pier = front.Slab(along - PierProudMetres, along + RangeWalls.ThicknessMetres + PierProudMetres, -RangeWalls.ThicknessMetres, PierProudMetres);
            surfaces.AddSolid(range.Walls, pier, range.FootMetres, range.EavesMetres);
        }
    }
}
