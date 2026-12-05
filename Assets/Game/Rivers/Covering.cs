using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public sealed class Covering
    {
        public Covering(GroundLine line, double halfWidthMetres)
        {
            Line = line;
            HalfWidthMetres = halfWidthMetres;
        }

        public GroundLine Line { get; }
        public double HalfWidthMetres { get; }
    }
}
