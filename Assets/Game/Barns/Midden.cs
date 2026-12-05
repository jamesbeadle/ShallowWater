using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class Midden
    {
        public const double RadiusMetres = 2.6;
        public const double HeightMetres = 1.1;
        private const int Sides = 12;
        private const double DepthShare = 0.8;
        private static readonly Offset Radii = new Offset(RadiusMetres, HeightMetres, RadiusMetres * DepthShare);

        public static void Heap(SurfaceShapes surfaces, WorldPoint foot)
        {
            surfaces.Add(Surface.Bank, Ball.Shaped(foot, Radii, Sides));
        }
    }
}
