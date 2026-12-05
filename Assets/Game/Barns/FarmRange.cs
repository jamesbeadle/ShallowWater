using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public sealed class FarmRange
    {
        private const double Half = 0.5;

        private readonly Fabric fabric;

        public FarmRange(Plot plot, Fabric fabric)
        {
            Plot = plot;
            this.fabric = fabric;
        }

        public Plot Plot { get; }
        public Surface Walls => fabric.Walls;
        public Surface Roof => fabric.Roof;
        public double LengthMetres => Plot.LengthMetres;
        public double FootMetres => Heights.GroundMetres;
        public double EavesMetres => FootMetres + fabric.EavesMetres;
        public double HalfSpanMetres => Plot.DepthMetres * Half;
        public double RidgeMetres => EavesMetres + HalfSpanMetres * fabric.RoofRisePerMetre;
        public Rise Storey => new Rise(FootMetres, EavesMetres);
        public Pitch Pitch => new Pitch(HalfSpanMetres, RidgeMetres, fabric.RoofRisePerMetre);
    }
}
