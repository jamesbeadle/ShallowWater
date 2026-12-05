using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public sealed class RailwayTests
    {
        private const double Tolerance = 0.001;
        private const double Halfway = 0.5;

        [Test]
        public void LevelRunsBetweenTracedPoints()
        {
            var line = new GroundLine(new[] { new GroundPoint(0, 0), new GroundPoint(0, Lines.LengthMetres) });
            var railway = new Railway(line, new[] { TrackBed.OnTheGroundMetres, Lines.HighBankMetres });
            Assert.That(railway.LevelAt(Lines.LengthMetres * Halfway), Is.EqualTo(Lines.HighBankMetres * Halfway).Within(Tolerance));
        }

        [Test]
        public void LineWithoutLevelsLiesFlat()
        {
            var line = new GroundLine(new[] { new GroundPoint(0, 0), new GroundPoint(0, Lines.LengthMetres) });
            var railway = new Railway(line, new double[0]);
            Assert.That(railway.DeepestEarthworkMetres, Is.EqualTo(TrackBed.OnTheGroundMetres));
            Assert.That(railway.CessMetresAt(0), Is.GreaterThan(Heights.GroundMetres));
        }

        [Test]
        public void RailsRideAboveTheCess()
        {
            var railway = Lines.RunningNorthAt(Lines.HighBankMetres);
            Assert.That(railway.RailMetresAt(0), Is.GreaterThan(railway.CessMetresAt(0)));
        }

        [Test]
        public void HigherBankReachesWider()
        {
            var low = Lines.RunningNorthAt(TrackBed.OnTheGroundMetres);
            var high = Lines.RunningNorthAt(Lines.HighBankMetres);
            Assert.That(high.ReachMetres, Is.GreaterThan(low.ReachMetres));
        }
    }
}
