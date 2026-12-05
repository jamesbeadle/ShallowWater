using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class CoatButton
    {
        private const double FlatShare = 0.45;

        public static Shape At(WorldPoint centre, double radiusMetres)
        {
            var flattened = new Offset(radiusMetres, radiusMetres, radiusMetres * FlatShare);
            return Ball.Shaped(centre, flattened, AskewForm.FeatureSides);
        }
    }
}
