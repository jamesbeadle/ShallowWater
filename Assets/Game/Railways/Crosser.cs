using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public sealed class Crosser
    {
        public Crosser(GroundLine line, double halfWidthMetres, CrosserKind kind)
        {
            Line = line;
            HalfWidthMetres = halfWidthMetres;
            Kind = kind;
        }

        public GroundLine Line { get; }
        public double HalfWidthMetres { get; }
        public CrosserKind Kind { get; }
    }
}
