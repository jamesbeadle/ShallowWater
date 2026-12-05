using System;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Obstructions;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class ChainAcrossTests
    {
        private const double IntoTheArmMetres = 25;
        private const double NearTheMiddleMetres = 1;

        private SurfaceShapes chain;

        [SetUp]
        public void HangTheChain()
        {
            chain = ChainAcross.Hung(CutFrame.Across(StraightCut.HeadingNorth(), IntoTheArmMetres));
        }

        [Test]
        public void HangsClearOfTheWater()
        {
            var overTheWater = StraightCut.PointsOf(chain).Where(point => Math.Abs(point.East) < PoundLimits.ChannelHalfWidthMetres);
            Assert.That(overTheWater.Min(point => point.Height), Is.GreaterThan(Heights.WaterMetres));
        }

        [Test]
        public void SagsInTheMiddle()
        {
            var links = StraightCut.PointsOf(chain).ToList();
            var atTheMiddle = links.Where(point => Math.Abs(point.East) < NearTheMiddleMetres).Max(point => point.Height);
            var atThePosts = links.Where(point => Math.Abs(point.East) > PoundLimits.ChannelHalfWidthMetres).Max(point => point.Height);
            Assert.That(atTheMiddle, Is.LessThan(atThePosts));
        }

        [Test]
        public void IsAllIron()
        {
            Assert.That(StraightCut.SurfacesOf(chain), Is.EquivalentTo(new[] { Surface.Iron }));
        }
    }
}
