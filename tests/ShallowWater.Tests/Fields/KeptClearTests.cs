using NUnit.Framework;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Ground;

namespace ShallowWater.Tests
{
    public sealed class KeptClearTests
    {
        private const double ReachMetres = 40;
        private static readonly GroundPoint Middle = new GroundPoint(500, 500);

        [Test]
        public void HedgesKeepOffAYard()
        {
            var keptClear = new KeptClear();
            keptClear.AroundAYard(Middle, ReachMetres);
            Assert.That(keptClear.IsNear(new GroundPoint(520, 520)), Is.True);
            Assert.That(keptClear.IsNear(new GroundPoint(540, 540)), Is.False);
        }
    }
}
