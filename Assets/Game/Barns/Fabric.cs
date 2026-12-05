using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public readonly struct Fabric
    {
        public Fabric(double eavesMetres, double roofRisePerMetre, Surface walls, Surface roof)
        {
            EavesMetres = eavesMetres;
            RoofRisePerMetre = roofRisePerMetre;
            Walls = walls;
            Roof = roof;
        }

        public double EavesMetres { get; }
        public double RoofRisePerMetre { get; }
        public Surface Walls { get; }
        public Surface Roof { get; }
    }
}
