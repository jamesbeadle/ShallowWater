using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Bridges
{
    public readonly struct PathPoint
    {
        public PathPoint(GroundPoint place, GroundPoint outwards, double fromTheCrownMetres)
        {
            Place = place;
            Outwards = outwards;
            FromTheCrownMetres = fromTheCrownMetres;
        }

        public GroundPoint Place { get; }
        public GroundPoint Outwards { get; }
        public double FromTheCrownMetres { get; }
    }
}
