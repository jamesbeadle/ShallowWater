namespace ShallowWater.Game.Railways
{
    public static class ArcadeShapes
    {
        public static void Raise(RailwayShapes shapes, Railway railway, Arcade arcade)
        {
            foreach (var archway in arcade.Archways) ArchwayShapes.Raise(shapes, railway, archway);
            PierShapes.Raise(shapes, railway, arcade);
            foreach (var side in Sides.Both) Parapets.Raise(shapes.Raised, railway, arcade, side);
        }
    }
}
