using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Farmyard;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Steadings;
using Stackyard = ShallowWater.Game.Farmyard.Farmyard;

namespace ShallowWater.Tests
{
    public sealed class HomeFarmTests
    {
        private const int OnlyDunstall = 1;

        [Test]
        public void StandsBehindTheStackyard()
        {
            var yard = Stackyard.DunstallOn(StraightCut.HeadingNorth());
            var steading = HomeFarm.Behind(yard);
            var backFence = FromTheWater(yard, yard.Place(0, -Stackyard.HalfWidthMetres));
            var nearest = Homestead.FootingCorners(steading).Min(corner => FromTheWater(yard, corner));
            Assert.That(nearest, Is.GreaterThan(backFence));
        }

        [Test]
        public void HouseLooksToTheWater()
        {
            var yard = Stackyard.DunstallOn(StraightCut.HeadingNorth());
            var plot = HomeFarm.Behind(yard).Plot;
            var backwards = plot.Backwards;
            Assert.That(backwards.Dot(yard.TowardsTheWater), Is.LessThan(0));
        }

        [Test]
        public void JoinsTheTracedFarms()
        {
            var farms = HomeFarm.Among(Enumerable.Empty<Steading>(), StraightCut.HeadingNorth());
            Assert.That(farms.Count, Is.EqualTo(OnlyDunstall));
            Assert.That(farms.Single().Name, Is.EqualTo(HomeFarm.Name));
        }

        [Test]
        public void StackyardGainsItsBarns()
        {
            var farm = FarmyardShapes.Of(Stackyard.DunstallOn(StraightCut.HeadingNorth()));
            Assert.That(StraightCut.SurfacesOf(farm.Shapes), Is.SupersetOf(new[] { Surface.CorrugatedIron, Surface.RoofTiles, Surface.Wall }));
        }

        private static double FromTheWater(Stackyard yard, GroundPoint place)
        {
            return (yard.Centre - place).Dot(yard.TowardsTheWater);
        }
    }
}
