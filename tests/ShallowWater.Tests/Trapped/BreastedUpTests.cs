using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public sealed class BreastedUpTests
    {
        private const double TouchingMetres = 0.2;
        private const double AbreastMetres = 0.01;
        private const double RoomToPassMetres = 2 * BoatSize.BeamMetres;
        private const double ASecondOrTwo = 1.5;
        private const double KnockMetresPerSecond = 0.3;
        private const double HasRangedMetres = 0.01;
        private const double ShortLineMetres = 3;

        private CanalPound pound;
        private MooredBoat butty;
        private MooredBoat motor;

        [SetUp]
        public void LayTheFleet()
        {
            pound = TheCut.Surveyed();
            var fleet = TrappedFleet.LaidAlong(pound);
            butty = fleet.Boats.Single(boat => !boat.IsAshore);
            motor = butty.MadeFastTo;
        }

        private HullPoint Beside()
        {
            var hers = butty.Hull;
            return HullPoint.On(motor.Hull, hers.Position);
        }

        [Test]
        public void ButtyLiesOutsideHerMotor()
        {
            var beside = Beside();
            Assert.That(beside.Ahead, Is.EqualTo(0).Within(AbreastMetres));
            Assert.That(beside.ToStarboard * motor.WaterSide, Is.EqualTo(BoatSize.BeamMetres).Within(TouchingMetres));
        }

        [Test]
        public void PairLeavesRoomToPass()
        {
            var hull = butty.Hull;
            var outerSide = hull.PointOf(new HullPoint(BoatSides.Amidships, butty.WaterSide * Hull.HalfBeamMetres));
            var water = pound.WaterPositionAt(outerSide);
            var toTheFarBank = pound.HalfWidth + PoundLimits.TowpathSide * water.Across;
            Assert.That(toTheFarBank, Is.GreaterThan(RoomToPassMetres));
        }

        [Test]
        public void ButtyTakesNoBollard()
        {
            Assert.That(butty.Bollards, Is.Empty);
            var form = butty.Form;
            Assert.That(form.HasEngine, Is.False);
        }

        [Test]
        public void PairRangesTogether()
        {
            var farAway = new BoatMotion(Trapped.Place, Sparrow.HeadingNorth);
            motor.Knock(KnockMetresPerSecond);
            Ticks.For(ASecondOrTwo, step =>
            {
                motor.Range(step, farAway);
                butty.Range(step, farAway);
            });
            var beside = Beside();
            Assert.That(Math.Abs(motor.RangedMetres), Is.GreaterThan(HasRangedMetres));
            Assert.That(beside.Ahead, Is.EqualTo(0).Within(AbreastMetres));
        }

        [Test]
        public void BreastLinesAreShort()
        {
            foreach (var line in new[] { BreastLines.AtTheBow(butty), BreastLines.AtTheStern(butty) })
            {
                var places = line.Points.Select(point => point.Place).ToList();
                var start = places.First();
                Assert.That(places.Max(place => start.DistanceTo(place)), Is.LessThan(ShortLineMetres));
            }
        }
    }
}
