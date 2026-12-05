using System;
using NUnit.Framework;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Wildlife;

namespace ShallowWater.Tests
{
    public sealed class ShotTests
    {
        private const double NearMetres = 30;
        private const double FarMetres = 60;
        private const double BeyondTheFlightMetres = 120;
        private const double WideMetres = 2;
        private const double JustWideMetres = 0.6;
        private const double OnTheLine = 0;
        private const int Seed = 1938;

        private static readonly WorldPoint Muzzle = new WorldPoint(0, 0, 0);
        private static readonly Flight Northward = new Flight(Muzzle, new WorldPoint(0, 0, 90));
        private static readonly Random Chance = new Random(Seed);

        [Test]
        public void HitsARookInLine()
        {
            var rook = RookAt(OnTheLine, NearMetres);
            Assert.That(Shot.Hit(Northward, new[] { rook }), Is.SameAs(rook));
        }

        [Test]
        public void MissesARookStandingWide()
        {
            var rook = RookAt(WideMetres, NearMetres);
            Assert.That(Shot.Hit(Northward, new[] { rook }), Is.Null);
        }

        [Test]
        public void TakesTheNearerOfTwo()
        {
            var near = RookAt(OnTheLine, NearMetres);
            var far = RookAt(OnTheLine, FarMetres);
            Assert.That(Shot.Hit(Northward, new[] { far, near }), Is.SameAs(near));
        }

        [Test]
        public void MissesBeyondTheFlight()
        {
            var rook = RookAt(OnTheLine, BeyondTheFlightMetres);
            Assert.That(Shot.Hit(Northward, new[] { rook }), Is.Null);
        }

        [Test]
        public void MissesWhatIsBehind()
        {
            var rook = RookAt(OnTheLine, -NearMetres);
            Assert.That(Shot.Hit(Northward, new[] { rook }), Is.Null);
        }

        [Test]
        public void ANearMissPassesClose()
        {
            var missed = RookAt(JustWideMetres, NearMetres);
            var farOff = RookAt(WideMetres + WideMetres, NearMetres);
            Assert.That(Shot.Hit(Northward, new[] { missed, farOff }), Is.Null);
            Assert.That(Shot.PassedCloseTo(Northward, new[] { missed, farOff }), Is.EqualTo(new[] { missed }));
        }

        private static Quarry RookAt(double east, double north)
        {
            var habit = QuarryHabits.Of(QuarryKind.Rook);
            var perch = new[] { new WorldPoint(east, Muzzle.Height, north) };
            return new Quarry(QuarryKind.Rook, new Roaming(perch, habit, Chance), new Calling(habit, Chance));
        }
    }
}
