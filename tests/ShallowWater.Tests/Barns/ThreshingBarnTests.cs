using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class ThreshingBarnTests
    {
        private const double Half = 0.5;
        private const double EavesMetres = 4.7;
        private const double RoofRisePerMetre = 0.95;
        private const double Tolerance = 1e-9;

        [Test]
        public void GreatDoorsStandMidway()
        {
            var doorway = ThreshingBarn.GreatDoorway(Homestead.BarnLengthMetres);
            Assert.That(doorway.CentreAlong, Is.EqualTo(Homestead.BarnLengthMetres * Half).Within(Tolerance));
        }

        [Test]
        public void BreathersKeepOffTheDoors()
        {
            var doorway = ThreshingBarn.GreatDoorway(Homestead.BarnLengthMetres);
            var breathers = ThreshingBarn.BreathersAlong(Homestead.BarnLengthMetres);
            Assert.That(breathers.Any(breather => doorway.IsOver(breather.CentreAlong)), Is.False);
        }

        [Test]
        public void BrickBarnBreathes()
        {
            var surfaces = StraightCut.SurfacesOf(Homestead.Barn(BarnWalling.Brick));
            Assert.That(surfaces, Does.Contain(Surface.BarnShadow));
        }

        [Test]
        public void TimberFrameHasNoBreathers()
        {
            var surfaces = StraightCut.SurfacesOf(Homestead.Barn(BarnWalling.TimberFramed));
            Assert.That(surfaces, Does.Not.Contain(Surface.BarnShadow));
        }

        [Test]
        public void TimberFrameAddsTimber()
        {
            var framed = StraightCut.PointsOf(Homestead.Barn(BarnWalling.TimberFramed), Surface.Timber);
            var brick = StraightCut.PointsOf(Homestead.Barn(BarnWalling.Brick), Surface.Timber);
            Assert.That(framed.Count(), Is.GreaterThan(brick.Count()));
        }

        [Test]
        public void TilesRiseToTheRidge()
        {
            var tiles = StraightCut.PointsOf(Homestead.Barn(BarnWalling.Brick), Surface.RoofTiles);
            var ridge = Heights.GroundMetres + EavesMetres + ThreshingBarn.DepthMetres * Half * RoofRisePerMetre;
            Assert.That(tiles.Max(point => point.Height), Is.EqualTo(ridge).Within(Tolerance));
        }
    }
}
