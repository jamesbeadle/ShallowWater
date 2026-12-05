using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public sealed class Channel
    {
        public Channel(Surface water, double usualWidthMetres, double belowTheMeadowMetres)
        {
            Water = water;
            UsualWidthMetres = usualWidthMetres;
            WaterMetres = RiverHeights.MeadowMetres - belowTheMeadowMetres;
        }

        public Surface Water { get; }
        public double UsualWidthMetres { get; }
        public double WaterMetres { get; }
    }
}
