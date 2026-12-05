using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Tests
{
    public sealed class SteadingPlanTests
    {
        private const int BarnCowHouseAndDutchBarn = 3;
        private const int WithAShelterShed = 4;
        private const int WithAStableAndCartShed = 6;
        private const double InsideTheWallMetres = 0.2;

        [TestCase(YardPlan.LPlan, BarnCowHouseAndDutchBarn)]
        [TestCase(YardPlan.UPlan, WithAShelterShed)]
        [TestCase(YardPlan.Courtyard, WithAStableAndCartShed)]
        public void YardPlanSetsTheRanges(YardPlan yard, int ranges)
        {
            var plan = new SteadingPlan(Homestead.Ranged(yard));
            Assert.That(plan.Outbuildings().Count(), Is.EqualTo(ranges));
        }

        [TestCase(YardPlan.LPlan)]
        [TestCase(YardPlan.UPlan)]
        [TestCase(YardPlan.Courtyard)]
        public void EverythingStandsOnThePlot(YardPlan yard)
        {
            var steading = Homestead.Ranged(yard);
            var outline = steading.Outline;
            Assert.That(Homestead.FootingCorners(steading).Where(corner => IsOff(outline, corner)), Is.Empty);
        }

        [TestCase(YardPlan.LPlan)]
        [TestCase(YardPlan.UPlan)]
        [TestCase(YardPlan.Courtyard)]
        public void NoRangeStandsInAnother(YardPlan yard)
        {
            var plan = new SteadingPlan(Homestead.Ranged(yard));
            var ranges = plan.Outbuildings().Select(range => range.Plot).ToList();
            var footings = plan.Outbuildings().Select(range => range.Footing).ToList();
            var middles = ranges.Select(range => range.At(range.LengthMetres / 2, range.DepthMetres / 2)).ToList();
            var house = plan.House;
            var housePlot = house.Plot;
            middles.Add(housePlot.At(housePlot.LengthMetres / 2, housePlot.DepthMetres / 2));
            var overlapping = footings.Sum(footing => middles.Count(footing.IsAround));
            Assert.That(overlapping, Is.EqualTo(footings.Count));
        }

        [TestCase(YardPlan.LPlan)]
        [TestCase(YardPlan.UPlan)]
        [TestCase(YardPlan.Courtyard)]
        public void YardIsLeftOpen(YardPlan yard)
        {
            var plan = new SteadingPlan(Homestead.Ranged(yard));
            var layout = plan.Yard;
            var floor = layout.Floor;
            var corners = plan.Outbuildings().Select(range => range.Footing).SelectMany(footing => footing.Corners);
            Assert.That(corners.Where(corner => IsWellInside(floor, corner)), Is.Empty);
        }

        [Test]
        public void GroundCoversThePlot()
        {
            var surfaces = new SurfaceShapes();
            SteadingShapes.Raise(surfaces, Homestead.Ranged(YardPlan.Courtyard));
            var turf = StraightCut.PointsOf(surfaces, Surface.Grass);
            Assert.That(turf.Max(point => point.East) - turf.Min(point => point.East), Is.EqualTo(Steading.FrontageMetres).Within(InsideTheWallMetres));
        }

        private static bool IsOff(GroundRing outline, GroundPoint corner)
        {
            var isOffEastToWest = corner.East < outline.West || corner.East > outline.East;
            var isOffNorthToSouth = corner.North < outline.South || corner.North > outline.North;
            return isOffEastToWest || isOffNorthToSouth;
        }

        private static bool IsWellInside(GroundRing floor, GroundPoint corner)
        {
            var isInsideEastToWest = corner.East > floor.West + InsideTheWallMetres && corner.East < floor.East - InsideTheWallMetres;
            var isInsideNorthToSouth = corner.North > floor.South + InsideTheWallMetres && corner.North < floor.North - InsideTheWallMetres;
            return isInsideEastToWest && isInsideNorthToSouth;
        }
    }
}
