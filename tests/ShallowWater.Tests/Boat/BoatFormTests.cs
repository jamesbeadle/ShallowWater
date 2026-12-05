using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class BoatFormTests
    {
        private const double Tolerance = 0.001;
        private const double SternPostMetres = 0.1;
        private const double CounterMetres = 0.5;
        private const double Amidships = 0;

        private static readonly BoatForm Butty = new BoatForm(BoatKind.Butty, CabinDoors.PinnedBack);
        private static readonly BoatForm ShutUp = new BoatForm(BoatKind.Motor, CabinDoors.Shut);

        private static Shape Painted(BoatForm form, Surface surface)
        {
            var surfaces = BoatShapes.MooredAtTheOrigin(form);
            return surfaces.BySurface[surface];
        }

        private static double FarthestAhead(BoatForm form, Surface surface)
        {
            return Painted(form, surface).Points.Max(point => point.North);
        }

        private static double WidestDoor(BoatForm form)
        {
            return Painted(form, Surface.BackDoors).Points.Max(point => Math.Abs(point.East));
        }

        [Test]
        public void SparrowKeepsHerLines()
        {
            var sparrow = BoatForm.OfSparrow;
            var lines = sparrow.Lines;
            foreach (var along in Hull.Stations(Hull.SternAlong, Hull.StemAlong)) Assert.That(lines.HalfBeamAt(along), Is.EqualTo(Hull.HalfBeamAt(along)).Within(Tolerance));
        }

        [Test]
        public void ButtyHasASternPost()
        {
            Assert.That(HullLines.OfAButty.HalfBeamAt(Hull.SternAlong), Is.LessThan(SternPostMetres));
            Assert.That(HullLines.OfAMotor.HalfBeamAt(Hull.SternAlong), Is.GreaterThan(CounterMetres));
            Assert.That(HullLines.OfAButty.HalfBeamAt(Amidships), Is.EqualTo(Hull.HalfBeamMetres).Within(Tolerance));
        }

        [Test]
        public void ButtyHasNoEngineRoom()
        {
            Assert.That(FarthestAhead(Butty, Surface.Cabin), Is.EqualTo(SparrowForm.EngineRoomAlong).Within(Tolerance));
            Assert.That(FarthestAhead(BoatForm.OfSparrow, Surface.Cabin), Is.EqualTo(SparrowForm.CabinFrontAlong).Within(Tolerance));
        }

        [Test]
        public void ButtyHoldReachesHerCabin()
        {
            var cloths = Painted(Butty, Surface.Cloths);
            Assert.That(cloths.Points.Min(point => point.North), Is.EqualTo(SparrowForm.EngineRoomAlong).Within(Tolerance));
        }

        [Test]
        public void ButtySteersWithAnEllum()
        {
            var ellum = BoatShapes.SternGearOf(Butty);
            var swanNeck = BoatShapes.SternGearOf(BoatForm.OfSparrow);
            Assert.That(ellum.BySurface.ContainsKey(Surface.Brass), Is.False);
            Assert.That(swanNeck.BySurface.ContainsKey(Surface.Brass), Is.True);
        }

        [Test]
        public void ShutDoorsFillTheDoorway()
        {
            Assert.That(WidestDoor(ShutUp), Is.EqualTo(SparrowForm.HatchHalfWidthMetres).Within(Tolerance));
            Assert.That(WidestDoor(BoatForm.OfSparrow), Is.GreaterThan(SparrowForm.HatchHalfWidthMetres + Tolerance));
        }
    }
}
