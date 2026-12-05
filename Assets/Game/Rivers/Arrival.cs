using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public readonly struct Arrival
    {
        public Arrival(GroundPoint place, double halfWidthMetres)
        {
            Place = place;
            HalfWidthMetres = halfWidthMetres;
        }

        public GroundPoint Place { get; }
        public double HalfWidthMetres { get; }
    }
}
