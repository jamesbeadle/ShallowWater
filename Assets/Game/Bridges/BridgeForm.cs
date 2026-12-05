using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Bridges
{
    public static class BridgeForm
    {
        public const double TowpathUnderTheArchMetres = 1.6;
        public const double SpringingMetres = Heights.WaterMetres + 1.85;
        public const double RiseMetres = 1.45;
        public const double RingDepthMetres = 0.34;
        public const double FillOverTheCrownMetres = 0.25;
        public const double AbutmentMetres = 0.9;
        public const double WallThicknessMetres = 0.34;
        public const double ParapetHeightMetres = 1;
        public const double WingMetres = 5;
        public const double WingSplayMetres = 0.8;
        public const double FootMetres = Heights.WaterMetres - 0.8;
        public const double RoadDeckHalfWidthMetres = 2.3;
        public const double TrackHalfWidthMetres = 1.6;
        public const double RampAlongTheRoadMetres = 50;
        public const double TrackRampMetres = 38;
        private const double Half = 0.5;

        public const double HalfSpanMetres = ChannelNeck.HoleHalfWidthMetres + TowpathUnderTheArchMetres * Half;
        public const double CrownAcrossMetres = PoundLimits.TowpathSide * TowpathUnderTheArchMetres * Half;
        public const double TowpathWallAcrossMetres = CrownAcrossMetres - HalfSpanMetres;
        public const double OffsideWallAcrossMetres = CrownAcrossMetres + HalfSpanMetres;
        public const double CrownMetres = SpringingMetres + RiseMetres + RingDepthMetres + FillOverTheCrownMetres;
        public const double AbutmentsEndMetres = HalfSpanMetres + AbutmentMetres;
        public const double PiersStandMetres = AbutmentsEndMetres + WingMetres;

        public static double SplayAt(double fromTheCrownMetres)
        {
            var alongTheWing = (fromTheCrownMetres - AbutmentsEndMetres) / WingMetres;
            var share = System.Math.Clamp(alongTheWing, 0, 1);
            return WingSplayMetres * share * share;
        }
    }
}
