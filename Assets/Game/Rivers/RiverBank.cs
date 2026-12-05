using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public sealed class RiverBank : IWaterside
    {
        private const double CutByTheStreamBend = 0.4;
        private const double NoTwoBanksAlikeMetres = 7919;
        private const double TreesStandBackShare = 0.5;
        private const double UngrazedStretchesReadFromMetres = 4001;

        private readonly Watercourse water;
        private readonly IReadOnlyList<Station> stations;
        private readonly Span whole;
        private readonly double side;
        private readonly Crossings crossings;
        private readonly double growthFrom;

        public RiverBank(Reach reach, double side, Crossings crossings)
        {
            this.side = side;
            this.crossings = crossings;
            water = reach.Water;
            stations = reach.Stations;
            var foot = reach.Foot;
            var head = reach.Head;
            var start = foot.Centre;
            whole = new Span(foot.Along, head.Along);
            growthFrom = Math.Abs(start.East) + Math.Abs(start.North) + side * NoTwoBanksAlikeMetres;
        }

        public IReadOnlyList<MarginHabit> Habits => water.IsABrook ? MarginHabits.OfABrook : MarginHabits.LeftToGrow;

        public IEnumerable<double> WildAlongs(double stepMetres, double clearOfCrossingsMetres)
        {
            var last = whole.To - clearOfCrossingsMetres;
            for (var along = whole.From + clearOfCrossingsMetres; along <= last; along += stepMetres)
            {
                if (IsWild(along, clearOfCrossingsMetres)) yield return along;
            }
        }

        public MarginGrowth GrowthAt(double along)
        {
            var grown = MarginGrowth.At(growthFrom + along);
            var ungrazed = MarginGrowth.At(growthFrom + along + UngrazedStretchesReadFromMetres);
            return grown.WithFewerTrees(ungrazed.Trees);
        }

        public WorldPoint PointAt(double along, double fromTheWaterMetres)
        {
            return SlopeAt(along).PointFromTheWater(fromTheWaterMetres);
        }

        public WorldPoint TreeFootAt(double along, double fromTheWaterMetres)
        {
            return SlopeAt(along).PointBehindTheTop(fromTheWaterMetres * TreesStandBackShare);
        }

        public double BearingToTheWater(double along)
        {
            var station = ReachStations.At(stations, along);
            var towardsTheWater = station.Spread * -side;
            return towardsTheWater.Bearing;
        }

        private BankSlope SlopeAt(double along)
        {
            var station = ReachStations.At(stations, along);
            return new BankSlope(station, RiverSection.BankOf(water, station, side), side);
        }

        private bool IsWild(double along, double clearOfCrossingsMetres)
        {
            if (crossings.IsWithin(along, clearOfCrossingsMetres)) return false;
            var station = ReachStations.At(stations, along);
            var isCutByTheStream = station.Bend * side > CutByTheStreamBend;
            return !station.IsOpenOn(side) && !isCutByTheStream;
        }
    }
}
