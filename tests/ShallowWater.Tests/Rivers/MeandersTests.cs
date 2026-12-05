using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Tests
{
    public sealed class MeandersTests
    {
        private const double TightRadiusMetres = 40;
        private const double WideRadiusMetres = 400;
        private const double Straight = 0;

        [Test]
        public void StraightWaterHasNoBends()
        {
            var river = Waters.RiverRunningNorth();
            var bends = Meanders.BendsOf(river.Line, river.WidthMetres);
            Assert.That(bends, Is.All.EqualTo(Straight));
        }

        [Test]
        public void LeftTurnPutsRightOutside()
        {
            var bends = Meanders.BendsOf(Waters.CurvingLeft(TightRadiusMetres), Waters.RiverWidthMetres);
            Assert.That(Middle(bends), Is.GreaterThan(Straight));
        }

        [Test]
        public void TighterBendsAreSharper()
        {
            var tight = Meanders.BendsOf(Waters.CurvingLeft(TightRadiusMetres), Waters.RiverWidthMetres);
            var wide = Meanders.BendsOf(Waters.CurvingLeft(WideRadiusMetres), Waters.RiverWidthMetres);
            Assert.That(Middle(tight), Is.GreaterThan(Middle(wide)));
        }

        private static double Middle(double[] bends)
        {
            return bends[bends.Length / 2];
        }
    }
}
