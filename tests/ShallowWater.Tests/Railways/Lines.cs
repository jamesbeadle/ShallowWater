using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public static class Lines
    {
        public const double LengthMetres = 600;
        public const double RoadCrossesAtNorth = 300;
        public const double RoadHalfWidthMetres = 4;
        public const double HighBankMetres = 7;
        public const double DeepCuttingMetres = -7;
        private const double StepMetres = 10;
        private const double RoadReachMetres = 100;

        public static Railway RunningNorthAt(double levelMetres)
        {
            var steps = (int)(LengthMetres / StepMetres);
            var points = Enumerable.Range(0, steps + 1).Select(step => new GroundPoint(0, step * StepMetres)).ToList();
            return new Railway(new GroundLine(points), points.Select(point => levelMetres));
        }

        public static Crosser RoadRunningEast()
        {
            return RoadSlanting(0);
        }

        public static Crosser RoadSlanting(double northForEachMetreEast)
        {
            var west = new GroundPoint(-RoadReachMetres, RoadCrossesAtNorth - RoadReachMetres * northForEachMetreEast);
            var east = new GroundPoint(RoadReachMetres, RoadCrossesAtNorth + RoadReachMetres * northForEachMetreEast);
            return new Crosser(new GroundLine(new[] { west, east }), RoadHalfWidthMetres, CrosserKind.Road);
        }

        public static RailwayWorks WorksAt(double levelMetres, params Span[] viaducts)
        {
            return RailwayWorks.Of(RunningNorthAt(levelMetres), new List<Crosser> { RoadRunningEast() }, viaducts);
        }
    }
}
