using System.Collections.Generic;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class RangeWalls
    {
        public const double ThicknessMetres = 0.23;
        public static readonly IReadOnlyList<Opening> Unbroken = new List<Opening>();

        public static void Pierce(SurfaceShapes surfaces, FarmRange range, WallFace face, IReadOnlyList<Opening> openings)
        {
            surfaces.Add(range.Walls, PiercedWall.Around(face, openings));
        }

        public static void RaiseEnds(SurfaceShapes surfaces, FarmRange range)
        {
            var plot = range.Plot;
            var storey = range.Storey;
            RaiseEnd(surfaces, range, plot.LeftEnd(storey));
            RaiseEnd(surfaces, range, plot.RightEnd(storey));
        }

        public static void LineTheInside(SurfaceShapes surfaces, FarmRange range)
        {
            var plot = range.Plot;
            var storey = range.Storey;
            Pierce(surfaces, range, SeenFromWithin(plot.Back(storey)), Unbroken);
            RaiseEnd(surfaces, range, SeenFromWithin(plot.LeftEnd(storey)));
            RaiseEnd(surfaces, range, SeenFromWithin(plot.RightEnd(storey)));
        }

        private static void RaiseEnd(SurfaceShapes surfaces, FarmRange range, WallFace end)
        {
            Pierce(surfaces, range, end, Unbroken);
            surfaces.Add(range.Walls, RunWalls.Gable(end, range.RidgeMetres));
        }

        private static WallFace SeenFromWithin(WallFace face)
        {
            var inner = face.Inset(ThicknessMetres);
            return new WallFace(inner.To, inner.From, inner.Rise);
        }
    }
}
