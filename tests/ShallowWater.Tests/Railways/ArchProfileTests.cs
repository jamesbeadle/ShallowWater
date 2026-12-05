using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public sealed class ArchProfileTests
    {
        private const double Tolerance = 0.001;
        private const double CrownMetres = 8;
        private const double FootMetres = 0;
        private const double Semicircular = 0.5;
        private const double Flat = 0;
        private const double RingDepthMetres = 0.45;
        private static readonly Span Opening = new Span(10, 20);

        [Test]
        public void CrownTopsTheArch()
        {
            var soffit = ArchProfile.Turned(Opening, CrownMetres, FootMetres, Semicircular).Soffit();
            Assert.That(soffit.Max(point => point.HeightMetres), Is.EqualTo(CrownMetres).Within(Tolerance));
        }

        [Test]
        public void ArchSpringsLevelBothSides()
        {
            var profile = ArchProfile.Turned(Opening, CrownMetres, FootMetres, Semicircular);
            var soffit = profile.Soffit();
            Assert.That(soffit.First().HeightMetres, Is.EqualTo(profile.SpringMetres).Within(Tolerance));
            Assert.That(soffit.Last().HeightMetres, Is.EqualTo(profile.SpringMetres).Within(Tolerance));
        }

        [Test]
        public void LowArchKeepsItsJambs()
        {
            var low = ArchProfile.Turned(Opening, Opening.Length * Semicircular, FootMetres, Semicircular);
            Assert.That(low.SpringMetres, Is.GreaterThan(FootMetres));
        }

        [Test]
        public void GirderSoffitIsFlat()
        {
            var profile = ArchProfile.Turned(Opening, CrownMetres, FootMetres, Flat);
            Assert.That(profile.IsFlat, Is.True);
            Assert.That(profile.Soffit().All(point => point.HeightMetres == CrownMetres), Is.True);
        }

        [Test]
        public void RingLiesOutsideTheSoffit()
        {
            var profile = ArchProfile.Turned(Opening, CrownMetres, FootMetres, Semicircular);
            var crownOfTheRing = profile.Ring(RingDepthMetres).Max(point => point.HeightMetres);
            Assert.That(crownOfTheRing, Is.EqualTo(CrownMetres + RingDepthMetres).Within(Tolerance));
        }
    }
}
