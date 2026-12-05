using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Locks
{
    public static class LockMeasures
    {
        public const double ChamberHalfWidthMetres = 1.1;
        public const double RiseMetres = 2.08;
        public const double LocksideMetres = Heights.BankTopMetres + RiseMetres;
        public const double UpperWaterMetres = Heights.WaterMetres + RiseMetres;
        public const double FootMetres = -1.2;
        public const double CopingDepthMetres = 0.15;
        public const double CopingWidthMetres = 0.45;
        public const double CopingNoseMetres = 0.03;
        public const double UnderTheCopingMetres = LocksideMetres - CopingDepthMetres;
        public const double PavingMetres = LocksideMetres - 0.02;
        public const double LengthMetres = 26;
        public const double BottomGatesAheadMetres = 1.2;
        public const double TopGateAheadMetres = 23.6;
        public const double HeadPlanksAheadMetres = 25.3;
        public const double CillMetres = 0.78;
        public const double BeamMetres = LocksideMetres + 0.95;
        public const double BatterRunPerMetre = 1.5;
    }
}
