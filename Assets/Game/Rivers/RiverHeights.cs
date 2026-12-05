using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class RiverHeights
    {
        public const double MeadowMetres = Heights.GroundMetres;
        public const double RiverBelowTheMeadowMetres = 1.2;
        public const double BrookBelowTheMeadowMetres = 0.7;
        public const double OpeningInTheGroundMetres = -0.21;
        public const double SkirtFootMetres = -0.4;
        public const double JoiningWaterStandsProudMetres = 0.01;
    }
}
