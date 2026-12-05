using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public readonly struct CulvertMouth
    {
        public const double LookingUpstream = 1;
        public const double LookingDownstream = -1;

        public CulvertMouth(Watercourse water, Station station, double looking)
        {
            Water = water;
            Station = station;
            Looking = looking;
        }

        public Watercourse Water { get; }
        public Station Station { get; }
        public double Looking { get; }

        public WallFace Face(double halfLengthMetres, Rise rise)
        {
            var spread = Station.Spread;
            var across = spread.Normalised * (halfLengthMetres * Looking);
            return new WallFace(Station.Centre - across, Station.Centre + across, rise);
        }
    }
}
