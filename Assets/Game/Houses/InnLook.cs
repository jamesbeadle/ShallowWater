using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public readonly struct InnLook
    {
        public InnLook(Surface walls, Surface roof, double frontageMetres, double eavesMetres)
        {
            Walls = walls;
            Roof = roof;
            FrontageMetres = frontageMetres;
            EavesMetres = eavesMetres;
        }

        public Surface Walls { get; }
        public Surface Roof { get; }
        public double FrontageMetres { get; }
        public double EavesMetres { get; }
    }
}
