using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class RiverSection
    {
        public const double LeftSide = -1;
        public const double RightSide = 1;
        public const int LeftBankTop = 1;
        public const int RightBankTop = 6;
        private const double Half = 0.5;
        private const double SkirtRunMetres = 3;
        private const double OpenBeyondTheReachMetres = 3;
        private const double MarginRoughnessMetres = 0.05;
        private const double BankTopRoughnessMetres = 0.06;
        private const double WanderShare = 0.2;
        private const double WanderScale = 0.1;
        private static readonly BankShares Straight = new BankShares(0, 0.06, 0.12, 0.2);
        private static readonly BankShares Cut = new BankShares(0.08, 0.01, 0.035, 0.08);
        private static readonly BankShares Shelving = new BankShares(-0.16, 0.28, 0.16, 0.3);

        public static double WidestReachOf(double widthMetres)
        {
            return widthMetres * (Half * (1 + WanderShare) + Shelving.ReachShare);
        }

        public static BandEdge[] Across(Watercourse water, Station station)
        {
            var left = BankOf(water, station, LeftSide);
            var right = BankOf(water, station, RightSide);
            return new[] { left[3], left[2], left[1], left[0], right[0], right[1], right[2], right[3] };
        }

        public static BandEdge[] BankOf(Watercourse water, Station station, double side)
        {
            if (station.IsOpenOn(side)) return OpenTo(water, station, side);
            var width = water.WidthMetres;
            var shares = Straight.Towards(Cut, Shelving, station.Bend * side);
            var bankPlace = station.Centre + station.Spread * (side * width * Half);
            var wander = 1 + WanderShare * Roughness.At(bankPlace * WanderScale);
            var edge = width * (Half * wander + shares.EdgeShare);
            var marginTop = edge + width * shares.MarginShare;
            var bankTop = marginTop + width * shares.SlopeShare;
            var rise = (RiverHeights.MeadowMetres - station.WaterMetres) * shares.MarginRise;
            return new[]
            {
                new BandEdge(side * edge, station.WaterMetres),
                new BandEdge(side * marginTop, station.WaterMetres + rise, MarginRoughnessMetres),
                new BandEdge(side * bankTop, RiverHeights.MeadowMetres, BankTopRoughnessMetres),
                new BandEdge(side * (bankTop + SkirtRunMetres), RiverHeights.SkirtFootMetres),
            };
        }

        private static BandEdge[] OpenTo(Watercourse water, Station station, double side)
        {
            var edge = new BandEdge(side * (water.ReachMetres + OpenBeyondTheReachMetres), station.WaterMetres);
            return new[] { edge, edge, edge, edge };
        }
    }
}
