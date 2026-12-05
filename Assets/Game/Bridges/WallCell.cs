using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public readonly struct WallCell
    {
        private readonly BridgeWall wall;
        private readonly double from;
        private readonly double to;

        public WallCell(BridgeWall wall, double from, double to)
        {
            this.wall = wall;
            this.from = from;
            this.to = to;
        }

        public void Face(Shape shape, WallEdge first, WallEdge second, WorldPoint seenFrom)
        {
            var corners = new[] { On(first, from), On(first, to), On(second, to), On(second, from) };
            Facet.Add(shape, corners, seenFrom);
        }

        private WorldPoint On(WallEdge edge, double fromTheCrownMetres)
        {
            return wall.At(fromTheCrownMetres, edge.BeyondTheDeckEdgeMetres, edge.HeightAt(fromTheCrownMetres));
        }
    }
}
