using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Boat
{
    public static class SparrowShapes
    {
        public static SurfaceShapes MooredAtTheOrigin()
        {
            return BoatShapes.MooredAtTheOrigin(BoatForm.OfSparrow);
        }
    }
}
