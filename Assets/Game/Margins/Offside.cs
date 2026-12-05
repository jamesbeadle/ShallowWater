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
    public sealed class Offside
    {
        private const double Side = -PoundLimits.TowpathSide;
        private const double HalfTurnRadians = Math.PI;

        private readonly CanalPound pound;
        private readonly Crossings crossings;
        private readonly IReadOnlyList<Span> wildSpans;

        public Offside(CanalPound pound, Crossings crossings)
        {
            this.pound = pound;
            this.crossings = crossings;
            wildSpans = PoundStretches.Of(pound).Where(IsLeftToGrow).Select(stretch => stretch.Span).ToList();
        }

        public IEnumerable<double> WildAlongs(double stepMetres, double clearOfCrossingsMetres)
        {
            var steps = wildSpans.SelectMany(span => Steps(span, stepMetres));
            return steps.Where(along => !crossings.IsWithin(along, clearOfCrossingsMetres));
        }

        public WorldPoint PointAt(double along, double fromTheWaterMetres)
        {
            var across = Side * (pound.HalfWidth + fromTheWaterMetres);
            var place = pound.GroundPointAt(new WaterPosition(along, across));
            var upTheSlope = Shares.Between(fromTheWaterMetres, 0, CanalSection.SoftEdgeWidthMetres);
            var height = Heights.WaterMetres + (Heights.BankTopMetres - Heights.WaterMetres) * upTheSlope;
            return new WorldPoint(place.East, height, place.North);
        }

        public double BearingToTheWater(double along)
        {
            var awayFromTheWater = GroundPoint.Facing(pound.BearingAt(along)).RightAngleClockwise * Side;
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
