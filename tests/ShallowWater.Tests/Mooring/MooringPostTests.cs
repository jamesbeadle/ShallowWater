using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class MooringPostTests
    {
        private const double ThreeMetres = 3;
        private const double FourMetres = 4;
        private const double FiveMetres = 5;
        private const double StudHeightMetres = 1.2;
        private const double Tolerance = 1e-9;

        private static readonly GroundPoint Post = new GroundPoint(0, 0);
        private static readonly GroundPoint JustWithinReach = new GroundPoint(MooringPosts.ReachMetres / 2, 0);
        private static readonly GroundPoint JustOutOfReach = new GroundPoint(MooringPosts.ReachMetres * 2, 0);

        [Test]
        public void ReachesAPostCloseBy()
        {
            Assert.That(MooringPosts.IsWithinReach(JustWithinReach, Posts.At(Post)), Is.True);
            Assert.That(MooringPosts.IsWithinReach(JustOutOfReach, Posts.At(Post)), Is.False);
        }

        [Test]
        public void KneelsInPlaceWhenClose()
        {
            var kneeling = MooringPosts.KneelingBeside(Post, Posts.At(Post));
            Assert.That(kneeling.IsSamePlaceAs(Post), Is.True);
        }

        [Test]
        public void KneelsCloserFromAfar()
        {
            var kneeling = MooringPosts.KneelingBeside(JustOutOfReach, Posts.At(Post));
            Assert.That(kneeling.DistanceTo(Post), Is.LessThan(JustWithinReach.DistanceTo(Post)));
            Assert.That(kneeling.East, Is.GreaterThan(Post.East));
        }

        [Test]
        public void TakesUpTheGroundDistance()
        {
            var onTheBoat = new WorldPoint(ThreeMetres, StudHeightMetres, FourMetres);
            var line = LaidLine.TakenUpBetween(onTheBoat, Posts.At(Post));
            Assert.That(line.LengthMetres, Is.EqualTo(FiveMetres).Within(Tolerance));
            Assert.That(line.Anchor.IsSamePlaceAs(Post), Is.True);
        }
    }
}
