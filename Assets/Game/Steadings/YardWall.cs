using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Steadings
{
    public readonly struct YardWall
    {
        public const double HeightMetres = 1.5;
        private const double HalfThicknessMetres = 0.115;
        private const double CopingOversailsMetres = 0.03;
        private const double CopingDepthMetres = 0.08;
        private const double Half = 0.5;

        private readonly GroundPoint from;
        private readonly GroundPoint to;

        public YardWall(GroundPoint from, GroundPoint to)
        {
            this.from = from;
            this.to = to;
        }

        public GroundRing Footing => Course(HalfThicknessMetres);

        public void Raise(SurfaceShapes surfaces)
        {
            var top = Heights.GroundMetres + HeightMetres;
            surfaces.AddSolid(Surface.Wall, Footing, Heights.GroundMetres, top);
            surfaces.AddBlock(Surface.Brickwork, Course(HalfThicknessMetres + CopingOversailsMetres), top, top + CopingDepthMetres);
        }

        private GroundRing Course(double halfThicknessMetres)
        {
            var run = to - from;
            return Footprints.Oblong(from + run * Half, run.Normalised, run.Length * Half, halfThicknessMetres);
        }
    }
}
