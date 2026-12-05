using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Tests
{
    public sealed class LinePullTests
    {
        private const double PostAbeamMetres = 5;
        private const double SlackLineMetres = 6;
        private const double TautLineMetres = PostAbeamMetres - LinePull.GiveMetres / 2;
        private const double AtFullStretchMetres = PostAbeamMetres - LinePull.GiveMetres;
        private const double FarTooShortMetres = 1;
        private const double None = 0;
        private const double Tolerance = 1e-6;

        private static readonly GroundPoint Still = new GroundPoint(0, 0);
        private static readonly GroundPoint PostAbeam = new GroundPoint(PostAbeamMetres, 0);
        private static readonly GroundPoint PostAbeamOfTheBow = new GroundPoint(PostAbeamMetres, BoatSize.HalfLengthMetres);
        private static readonly HullPoint Bow = new HullPoint(BoatSize.HalfLengthMetres, BoatSides.Amidships);

        [Test]
        public void ASlackLinePullsNothing()
        {
            var pull = PullAmidships(SlackLineMetres);
            Assert.That(pull.ToStarboard, Is.EqualTo(None));
            Assert.That(pull.Ahead, Is.EqualTo(None));
        }

        [Test]
        public void ATautLinePullsAshore()
        {
            var pull = PullAmidships(TautLineMetres);
            Assert.That(pull.ToStarboard, Is.GreaterThan(None));
            Assert.That(pull.Ahead, Is.EqualTo(None).Within(Tolerance));
            Assert.That(pull.Swinging, Is.EqualTo(None).Within(Tolerance));
        }

        [Test]
        public void PullsNoHarderThanFull()
        {
            var atFullStretch = PullAmidships(AtFullStretchMetres);
            var farTooShort = PullAmidships(FarTooShortMetres);
            Assert.That(farTooShort.ToStarboard, Is.EqualTo(atFullStretch.ToStarboard).Within(Tolerance));
        }

        [Test]
        public void ABowLineSwingsHer()
        {
            var pull = LinePull.On(Sparrow.Lying(), Bow, PostAbeamOfTheBow, Still, TautLineMetres);
            Assert.That(pull.Swinging, Is.GreaterThan(None));
        }

        [Test]
        public void NoReachPullsNothing()
        {
            var pull = LinePull.On(Sparrow.Lying(), CentreStud.OnTheHull, Sparrow.Berth, Still, None);
            Assert.That(pull.ToStarboard, Is.EqualTo(None));
        }

        private static BoatForces PullAmidships(double lineMetres)
        {
            return LinePull.On(Sparrow.Lying(), CentreStud.OnTheHull, PostAbeam, Still, lineMetres);
        }
    }
}
