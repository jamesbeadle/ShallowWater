using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Saving;
using ShallowWater.Game.Trapped;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public sealed class TrappedFleetTests
    {
        private const double WaterBetweenBoatsMetres = 3;
        private const double ClearMetres = BoatSize.LengthMetres + WaterBetweenBoatsMetres;
        private const double SameBollardMetres = 0.01;
        private const int BollardsToABoat = 2;

        private CanalPound pound;
        private TrappedFleet fleet;

        private IEnumerable<BoatMotion> Hulls => fleet.Boats.Select(boat => boat.Hull);
        private IEnumerable<MooredBoat> Ashore => fleet.Boats.Where(boat => boat.IsAshore);
        private List<GroundPoint> BollardsTaken => fleet.Boats.SelectMany(boat => boat.Bollards).ToList();

        [OneTimeSetUp]
        public void LayTheFleet()
        {
            pound = TheCut.Surveyed();
            fleet = TrappedFleet.LaidAlong(pound);
        }

        [Test]
        public void NoBoatOverlapsAnother()
        {
            var places = Ashore.Select(boat => boat.Hull).Select(hull => hull.Position).ToList();
            foreach (var place in places) Assert.That(places.Count(other => other.DistanceTo(place) < ClearMetres), Is.EqualTo(1));
        }

        [Test]
        public void LeavesSparrowsBerthClear()
        {
            var sparrow = GameStart.Fresh.BoatOn(pound);
            foreach (var hull in Hulls) Assert.That(hull.Position.DistanceTo(sparrow.Position), Is.GreaterThan(ClearMetres));
        }

        [Test]
        public void KeepsClearOfArmMouths()
        {
            var mouths = PoundStretches.Of(pound).Where(stretch => stretch.IsAtAnArmMouth).Select(stretch => stretch.Span).ToList();
            foreach (var hull in Hulls)
            {
                var along = pound.WaterPositionAt(hull.Position).Along;
                var berth = Span.Around(along, ClearMetres);
                Assert.That(mouths.Any(mouth => berth.IsAround(mouth.From) || berth.IsAround(mouth.To)), Is.False);
            }
        }

        [Test]
        public void EveryHullLiesAfloat()
        {
            var points = Hulls.SelectMany(hull => HullOutline.Points.Select(hull.PointOf));
            foreach (var point in points) Assert.That(Math.Abs(pound.WaterPositionAt(point).Across), Is.LessThan(pound.HalfWidth));
        }

        [Test]
        public void LeavesTheOtherBollardsFree()
        {
            var free = fleet.BollardsLeftFree(pound);
            var standing = Bollards.AlongThe(pound);
            Assert.That(free.Count, Is.EqualTo(standing.Count - Ashore.Count() * BollardsToABoat));
            foreach (var taken in BollardsTaken) Assert.That(free.Any(bollard => bollard.DistanceTo(taken) < SameBollardMetres), Is.False);
        }
    }
}
