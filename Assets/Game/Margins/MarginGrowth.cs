using ShallowWater.Game.Day;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Woods;

namespace ShallowWater.Game.Margins
{
    public readonly struct MarginGrowth
    {
        private const double ReedBedMetres = 90;
        private const double ReedBreakMetres = 21;
        private const double ReedBreakShare = 0.35;
        private const double ReedmaceStandMetres = 38;
        private const double SedgeTussockMetres = 13;
        private const double TreeLineMetres = 140;
        private const double PollardRowMetres = 220;
        private const int ReedBedSalt = 31;
        private const int ReedBreakSalt = 37;
        private const int ReedmaceSalt = 41;
        private const int SedgeSalt = 43;
        private const int TreeLineSalt = 47;
        private const int PollardRowSalt = 53;
        private const double ShadeOnTheReeds = 0.75;
        private const double ReedsOverTheSedge = 0.7;
        private static readonly double[] ReedsGrow = { 0.47, 0.6 };
        private static readonly double[] ReedmaceGrows = { 0.66, 0.76 };
        private static readonly double[] SedgeGrows = { 0.35, 0.55 };
        private static readonly double[] TreesLine = { 0.54, 0.66 };
        private static readonly double[] PollardsStand = { 0.6, 0.66 };

        private MarginGrowth(double sedge, double rush) : this()
        {
            Sedge = sedge;
            Rush = rush;
        }

        private MarginGrowth(double along) : this()
        {
            var bed = Noise(along, ReedBedMetres, ReedBedSalt) * (1 - ReedBreakShare);
            var broken = bed + Noise(along, ReedBreakMetres, ReedBreakSalt) * ReedBreakShare;
            Trees = Grown(Noise(along, TreeLineMetres, TreeLineSalt), TreesLine);
            Pollards = Grown(Noise(along, PollardRowMetres, PollardRowSalt), PollardsStand) * (1 - Trees);
            var light = 1 - Trees * ShadeOnTheReeds;
            Reedmace = Grown(Noise(along, ReedmaceStandMetres, ReedmaceSalt), ReedmaceGrows) * light;
            Reeds = Grown(broken, ReedsGrow) * light * (1 - Reedmace);
            Sedge = Grown(Noise(along, SedgeTussockMetres, SedgeSalt), SedgeGrows) * (1 - Reeds * ReedsOverTheSedge);
        }

        private MarginGrowth(MarginGrowth grown, double treeShare)
        {
            Reeds = grown.Reeds;
            Reedmace = grown.Reedmace;
            Sedge = grown.Sedge;
            Rush = grown.Rush;
            Trees = grown.Trees * treeShare;
            Pollards = grown.Pollards * treeShare;
        }

        public double Reeds { get; }
        public double Reedmace { get; }
        public double Sedge { get; }
        public double Rush { get; }
        public double Trees { get; }
        public double Pollards { get; }

        public static MarginGrowth At(double along)
        {
            return new MarginGrowth(along);
        }

        public static MarginGrowth KeptLow(double sedge, double rush)
        {
            return new MarginGrowth(sedge, rush);
        }

        public MarginGrowth WithFewerTrees(double treeShare)
        {
            return new MarginGrowth(this, treeShare);
        }

        public double Of(MarginPlant plant)
        {
            if (plant == MarginPlant.Reed) return Reeds;
            if (plant == MarginPlant.Reedmace) return Reedmace;
            if (plant == MarginPlant.Rush) return Rush;
            return Sedge;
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
