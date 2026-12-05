using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public sealed class RailwayShapes
    {
        public SurfaceShapes Raised { get; } = new SurfaceShapes();
        public SurfaceShapes Sunk { get; } = new SurfaceShapes();
        public Shape OpeningInTheGround { get; } = new Shape();
        public bool OpensTheGround => OpeningInTheGround.PointCount > 0;

        public Shape Standing(Surface surface)
        {
            return Raised.BySurface[surface];
        }

        public Shape InTheCutting(Surface surface)
        {
            return Sunk.BySurface[surface];
        }

        public static RailwayShapes Of(RailwayWorks works)
        {
            var shapes = new RailwayShapes();
            var railway = works.Railway;
            foreach (var stretch in works.Earthworks) Formation.Lay(shapes, railway, stretch, TrackSection.OnItsEarthworks);
            foreach (var arcade in works.Arcades)
            {
                Formation.Lay(shapes, railway, new Stretch(arcade.From, arcade.To), TrackSection.OnADeck);
                ArcadeShapes.Raise(shapes, railway, arcade);
            }
            foreach (var overbridge in works.Overbridges) OverbridgeShapes.Raise(shapes, railway, overbridge);
            return shapes;
        }
    }
}
