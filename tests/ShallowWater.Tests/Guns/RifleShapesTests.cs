using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class RifleShapesTests
    {
        private static readonly Rifle[] Each = { new RookRifle(), new SportingRifle() };

        [TestCaseSource(nameof(Each))]
        public void IsWalnutAndSteel(Rifle rifle)
        {
            var surfaces = SurfacesOf(rifle);
            Assert.That(surfaces, Does.Contain(Surface.GunStock));
            Assert.That(surfaces, Does.Contain(Surface.GunMetal));
        }

        [Test]
        public void OnlyOneHasASling()
        {
            Assert.That(SurfacesOf(new SportingRifle()), Does.Contain(Surface.GunSling));
            Assert.That(SurfacesOf(new RookRifle()), Does.Not.Contain(Surface.GunSling));
        }

        [Test]
        public void OnlyTheTelescopeHasGlass()
        {
            Assert.That(SurfacesOf(new SportingRifle()), Does.Contain(Surface.LampGlass));
            Assert.That(SurfacesOf(new RookRifle()), Does.Not.Contain(Surface.LampGlass));
        }

        private static IReadOnlyList<Surface> SurfacesOf(Rifle rifle)
        {
            var shapes = rifle.Shapes();
            var bySurface = shapes.BySurface;
            return bySurface.Keys.ToList();
        }
    }
}
