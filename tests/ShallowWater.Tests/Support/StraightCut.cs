using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public static class StraightCut
    {
        private const int Points = 31;
        private const double PointSpacingMetres = 10;
        private const double OnTheCentreLine = 0;

        public static CanalPound HeadingNorth()
        {
            var points = Enumerable.Range(0, Points).Select(point => new GroundPoint(OnTheCentreLine, point * PointSpacingMetres));
            return CanalPound.HuddlesfordToFazeley(new GroundLine(points));
        }

        public static IEnumerable<WorldPoint> PointsOf(SurfaceShapes surfaces)
        {
            var shapes = surfaces.BySurface;
            return shapes.Values.SelectMany(shape => shape.Points);
        }

        public static IEnumerable<Surface> SurfacesOf(SurfaceShapes surfaces)
        {
            var shapes = surfaces.BySurface;
            return shapes.Keys;
        }

        public static IEnumerable<WorldPoint> PointsOf(SurfaceShapes surfaces, Surface surface)
        {
            return surfaces.BySurface[surface].Points;
        }
    }
}
