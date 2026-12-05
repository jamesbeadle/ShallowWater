using System;
using ShallowWater.Game.Day;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public readonly struct BankSlope
    {
        private const int WaterEdge = 0;
        private const int BankTop = 2;

        private readonly Station station;
        private readonly BandEdge[] bank;
        private readonly double side;

        public BankSlope(Station station, BandEdge[] bank, double side)
        {
            this.station = station;
            this.bank = bank;
            this.side = side;
        }

        public WorldPoint PointFromTheWater(double metres)
        {
            return PointAt(Math.Abs(bank[WaterEdge].Offset) + metres);
        }

        public WorldPoint PointBehindTheTop(double metres)
        {
            return PointAt(Math.Abs(bank[BankTop].Offset) + metres);
        }

        private WorldPoint PointAt(double fromTheCentreMetres)
        {
            var place = station.Centre + station.Spread * (side * fromTheCentreMetres);
            return new WorldPoint(place.East, HeightAt(fromTheCentreMetres), place.North);
        }

        private double HeightAt(double fromTheCentreMetres)
        {
            for (var edge = WaterEdge; edge < BankTop; edge++)
            {
                var inner = bank[edge];
                var outer = bank[edge + 1];
                var reach = Math.Abs(outer.Offset);
                var isOnThisSlope = fromTheCentreMetres < reach;
                var upTheSlope = Shares.Between(fromTheCentreMetres, Math.Abs(inner.Offset), reach);
                if (isOnThisSlope) return inner.Height + (outer.Height - inner.Height) * upTheSlope;
            }
            return bank[BankTop].Height;
        }
    }
}
