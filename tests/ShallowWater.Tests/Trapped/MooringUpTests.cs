using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public sealed class MooringUpTests
    {
        private const double SameBollardMetres = 0.01;

        private CanalPound pound;
        private TrappedFleet fleet;

        private List<GroundPoint> BollardsTaken => fleet.Boats.SelectMany(boat => boat.Bollards).ToList();

        [OneTimeSetUp]
        public void LayTheFleet()
        {
            pound = TheCut.Surveyed();
            fleet = TrappedFleet.LaidAlong(pound);
        }

        [Test]
        public void EveryLineHasABollard()
        {
            var standing = Bollards.AlongThe(pound);
            foreach (var taken in BollardsTaken) Assert.That(standing.Any(bollard => bollard.DistanceTo(taken) < SameBollardMetres), Is.True);
        }

        [Test]
        public void NoLinesShareABollard()
        {
            var taken = BollardsTaken;
            foreach (var bollard in taken) Assert.That(taken.Count(other => other.DistanceTo(bollard) < SameBollardMetres), Is.EqualTo(1));
        }

        [Test]
        public void LinesLeadForeAndAft()
        {
            foreach (var boat in fleet.Boats.Where(boat => boat.IsAshore))
            {
                var bowBollard = HullPoint.On(boat.Hull, boat.Bollards.First());
                var sternBollard = HullPoint.On(boat.Hull, boat.Bollards.Last());
                Assert.That(bowBollard.Ahead, Is.GreaterThan(BoatSize.HalfLengthMetres));
                Assert.That(sternBollard.Ahead, Is.LessThan(-BoatSize.HalfLengthMetres));
            }
        }
    }
}
