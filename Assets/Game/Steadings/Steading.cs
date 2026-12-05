using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;

namespace ShallowWater.Game.Steadings
{
    public sealed class Steading
    {
        public const double FrontageMetres = 60;
        public const double DepthMetres = 52;
        private const double Half = 0.5;

        public Steading(string name, Plot plot, SteadingKind kind)
        {
            Name = name;
            Plot = plot;
            Kind = kind;
        }

        public string Name { get; }
        public Plot Plot { get; }
        public SteadingKind Kind { get; }
        public GroundRing Outline => Plot.Oblong(Plot.LengthMetres * Half, Plot.DepthMetres * Half, Plot.LengthMetres * Half, Plot.DepthMetres * Half);
        public GroundPoint Middle => Plot.At(Plot.LengthMetres * Half, Plot.DepthMetres * Half);
        public double ReachMetres => Middle.DistanceTo(Plot.FrontCorner);
    }
}
