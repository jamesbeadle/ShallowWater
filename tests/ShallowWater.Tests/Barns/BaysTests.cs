using NUnit.Framework;
using ShallowWater.Game.Barns;

namespace ShallowWater.Tests
{
    public sealed class BaysTests
    {
        private const double AboutABayMetres = 4;
        private const int EveryOther = 2;
        private const int Odd = 1;
        private const double Tolerance = 1e-9;

        [TestCase(8.0)]
        [TestCase(16.0)]
        [TestCase(21.0)]
        public void AlwaysLeavesAMiddleBay(double lengthMetres)
        {
            var bays = Bays.WithAMiddleBay(lengthMetres, AboutABayMetres);
            Assert.That(bays.Count % EveryOther, Is.EqualTo(Odd));
        }

        [TestCase(8.0)]
        [TestCase(21.0)]
        public void BaysFillTheLength(double lengthMetres)
        {
            var bays = Bays.Along(lengthMetres, AboutABayMetres);
            Assert.That(bays.StartOf(bays.Count), Is.EqualTo(lengthMetres).Within(Tolerance));
        }
    }
}
