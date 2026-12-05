using ShallowWater.Game.Boat;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Trapped
{
    public static class TrappedBoatShapes
    {
        public static SurfaceShapes MooredAtTheOrigin(BoatForm form)
        {
            var surfaces = new SurfaceShapes();
            foreach (var painted in BoatShapes.MooredAtTheOrigin(form).BySurface)
            {
                var isTheNamedCabin = painted.Key == Surface.Cabin;
                surfaces.Add(isTheNamedCabin ? Surface.PlainCabin : painted.Key, painted.Value);
            }
            return surfaces;
        }
    }
}
