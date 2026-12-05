using NUnit.Framework;
using ShallowWater.Game.Walking;

namespace ShallowWater.Tests
{
    public sealed class WindTests
    {
        private const double SpellSeconds = 10;
        private const double Standing = 0;
        private const double Fresh = 0;

        [Test]
        public void RunningTakesHisWind()
        {
            var wind = new Wind();
            Ticks.For(SpellSeconds, step => wind.Draw(step, WalkingPace.RunMetresPerSecond));
            Assert.That(wind.Share, Is.GreaterThan(Fresh));
        }

        [Test]
        public void WalkingKeepsHimFresh()
        {
            var wind = new Wind();
            Ticks.For(SpellSeconds, step => wind.Draw(step, WalkingPace.WalkMetresPerSecond));
            Assert.That(wind.Share, Is.EqualTo(Fresh));
        }

        [Test]
        public void StandingGetsItBack()
        {
            var wind = new Wind();
            Ticks.For(SpellSeconds, step => wind.Draw(step, WalkingPace.RunMetresPerSecond));
            var blown = wind.Share;
            Ticks.For(SpellSeconds, step => wind.Draw(step, Standing));
            Assert.That(wind.Share, Is.LessThan(blown));
        }
    }
}
