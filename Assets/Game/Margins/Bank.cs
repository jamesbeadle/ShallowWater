using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Day;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Margins
{
    public sealed class Bank : IWaterside
    {
        private const double HalfTurnRadians = Math.PI;

        private readonly CanalPound pound;
        private readonly Crossings crossings;
        private readonly IReadOnlyList<Span> wildSpans;
        private readonly double side;

        private Bank(CanalPound pound, Crossings crossings, double side, Func<Stretch, bool> isSoftEdged)
        {
            this.pound = pound;
            this.crossings = crossings;
            this.side = side;
            wildSpans = PoundStretches.Of(pound).Where(isSoftEdged).Select(stretch => stretch.Span).ToList();
        }

        public static Bank Offside(CanalPound pound, Crossings crossings)
        {
            return new Bank(pound, crossings, -PoundLimits.TowpathSide, IsLeftToGrow);
        }

        public static Bank TowpathSide(CanalPound pound, Crossings crossings)
        {
            return new Bank(pound, crossings, PoundLimits.TowpathSide, stretch => !stretch.HasHardEdge);
        }

        public IEnumerable<double> WildAlongs(double stepMetres, double clearOfCrossingsMetres)
        {
            var steps = wildSpans.SelectMany(span => Steps(span, stepMetres));
            return steps.Where(along => !crossings.IsWithin(along, clearOfCrossingsMetres));
        }

        public WorldPoint PointAt(double along, double fromTheWaterMetres)
        {
            var across = side * (pound.HalfWidth + fromTheWaterMetres);
            var place = pound.GroundPointAt(new WaterPosition(along, across));
            var upTheSlope = Shares.Between(fromTheWaterMetres, 0, CanalSection.SoftEdgeWidthMetres);
            var height = Heights.WaterMetres + (Heights.BankTopMetres - Heights.WaterMetres) * upTheSlope;
            return new WorldPoint(place.East, height, place.North);
        }

        public WorldPoint TreeFootAt(double along, double fromTheWaterMetres)
        {
            return PointAt(along, fromTheWaterMetres);
        }

        public double BearingToTheWater(double along)
        {
            var awayFromTheWater = GroundPoint.Facing(pound.BearingAt(along)).RightAngleClockwise * side;
            return awayFromTheWater.Bearing + HalfTurnRadians;
        }

        private static bool IsLeftToGrow(Stretch stretch)
        {
            return !stretch.HasHardEdge && !stretch.IsAtAnArmMouth;
        }

        private static IEnumerable<double> Steps(Span span, double stepMetres)
        {
            for (var along = span.From; along <= span.To - stepMetres; along += stepMetres) yield return along;
        }
    }
}
