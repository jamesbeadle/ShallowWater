using System;
using NUnit.Framework;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Wildlife;

namespace ShallowWater.Tests
{
    public sealed class QuarryTests
    {
        private const double AnInstant = 0.001;
        private const double LongEnoughToHear = 2;
        private const double LongEnoughToForget = 600;
        private const int Seed = 1938;
        private const int Trials = 200;
        private const int Half = 2;
        private const int OnThePerch = 0;

        private static readonly WorldPoint Gun = new WorldPoint(0, 0, 0);
        private static readonly WorldPoint Perch = new WorldPoint(0, 0, 150);
        private static readonly WorldPoint Nearer = new WorldPoint(0, 0, 100);
        private static readonly WorldPoint Farther = new WorldPoint(0, 0, 200);

        private Random chance;
        private Quarry rook;

        [SetUp]
        public void Perched()
        {
            chance = new Random(Seed);
            var habit = new Habit(0.2, 6, LongEnoughToForget, LongEnoughToForget, 1, Habit.Silent, Habit.Silent);
            rook = new Quarry(QuarryKind.Rook, new Roaming(new[] { Perch }, habit, chance), new Calling(habit, chance));
        }

        [Test]
        public void HearsTheShotLate()
        {
            rook.Hear(Gun, chance);
            rook.Live(AnInstant, chance);
            Assert.That(rook.Wariness, Is.Zero);
            rook.Live(LongEnoughToHear, chance);
            Assert.That(rook.Wariness, Is.GreaterThan(0));
        }

        [Test]
        public void GrowsWarierWithEachShot()
        {
            rook.Flush(Gun, chance);
            var once = rook.Wariness;
            rook.Flush(Gun, chance);
            Assert.That(rook.Wariness, Is.GreaterThan(once));
        }

        [Test]
        public void ForgetsInTime()
        {
            rook.Flush(Gun, chance);
            rook.Live(LongEnoughToForget, chance);
            Assert.That(rook.Wariness, Is.Zero);
        }

        [Test]
        public void TheDeadHearNothing()
        {
            rook.Kill();
            rook.Flush(Gun, chance);
            Assert.That(rook.Wariness, Is.Zero);
        }

        [Test]
        public void FleesAwayFromTheGun()
        {
            var stations = new[] { Perch, Nearer, Farther };
            var fledAway = 0;
            for (var trial = 0; trial < Trials; trial++)
            {
                var refuge = stations[Refuges.FartherOfTwo(stations, OnThePerch, Gun, chance)];
                var isTheFarther = refuge.North > Perch.North;
                if (isTheFarther) fledAway++;
            }
            Assert.That(fledAway, Is.GreaterThan(Trials / Half));
        }
    }
}
