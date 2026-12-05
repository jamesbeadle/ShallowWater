using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Margins
{
    public readonly struct MarginTuft
    {
        public MarginTuft(MarginPlant plant, WorldPoint foot, double heightMetres, double widthMetres, double seed)
        {
            Plant = plant;
            Foot = foot;
            HeightMetres = heightMetres;
            WidthMetres = widthMetres;
            Seed = seed;
        }

        public MarginPlant Plant { get; }
        public WorldPoint Foot { get; }
        public double HeightMetres { get; }
        public double WidthMetres { get; }
        public double Seed { get; }
    }
}
