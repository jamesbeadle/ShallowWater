using ShallowWater.Game.Day;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Woods;

namespace ShallowWater.Game.Margins
{
    public static class TowpathFringe
    {
        private const double SedgeTussockMetres = 17;
        private const double RushClumpMetres = 29;
        private const double WornReachMetres = 160;
        private const int SedgeSalt = 59;
        private const int RushSalt = 61;
        private const int WornSalt = 67;
        private static readonly double[] SedgeGrows = { 0.48, 0.66 };
        private static readonly double[] RushGrows = { 0.52, 0.7 };
        private static readonly double[] WornBare = { 0.62, 0.74 };

        public static MarginGrowth At(double along)
        {
            var unworn = 1 - Grown(Noise(along, WornReachMetres, WornSalt), WornBare);
            var rush = Grown(Noise(along, RushClumpMetres, RushSalt), RushGrows) * unworn;
            var sedge = Grown(Noise(along, SedgeTussockMetres, SedgeSalt), SedgeGrows) * unworn;
            return MarginGrowth.KeptLow(sedge, rush);
        }

        private static double Noise(double along, double patchMetres, int salt)
        {
            return WoodNoise.At(new GroundPoint(along, 0), patchMetres, salt);
        }

        private static double Grown(double noise, double[] thresholds)
        {
            return Shares.Between(noise, thresholds[0], thresholds[1]);
        }
    }
}
