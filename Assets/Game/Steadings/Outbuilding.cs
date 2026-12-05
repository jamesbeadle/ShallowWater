using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Steadings
{
    public sealed class Outbuilding
    {
        private const double Half = 0.5;

        private readonly Action<SurfaceShapes, Plot> raise;

        public Outbuilding(Plot plot, Action<SurfaceShapes, Plot> raise)
        {
            Plot = plot;
            this.raise = raise;
        }

        public Plot Plot { get; }
        public GroundRing Footing => Plot.Oblong(Plot.LengthMetres * Half, Plot.DepthMetres * Half, Plot.LengthMetres * Half, Plot.DepthMetres * Half);

        public void Raise(SurfaceShapes surfaces)
        {
            raise(surfaces, Plot);
        }
    }
}
