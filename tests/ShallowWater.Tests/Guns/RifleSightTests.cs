using System;
using NUnit.Framework;
using ShallowWater.Game.Guns;

namespace ShallowWater.Tests
{
    public sealed class RifleSightTests
    {
        private const double UnaidedDegrees = 60;
        private const double Power = 4;
        private const double Tolerance = 1e-9;
        private const double HalfTurnDegrees = 180;

        [Test]
        public void OpenSightsKeepTheView()
        {
            var open = RifleSight.Open;
            Assert.That(open.FieldOfViewDegrees(UnaidedDegrees), Is.EqualTo(UnaidedDegrees).Within(Tolerance));
            Assert.That(open.IsATelescope, Is.False);
        }

        [Test]
        public void ATelescopeNarrowsTheView()
        {
            var telescope = RifleSight.Telescope(Power);
            var view = telescope.FieldOfViewDegrees(UnaidedDegrees);
            Assert.That(telescope.IsATelescope, Is.True);
            Assert.That(HalfTangentOf(view) * Power, Is.EqualTo(HalfTangentOf(UnaidedDegrees)).Within(Tolerance));
        }

        private static double HalfTangentOf(double degrees)
        {
            return Math.Tan(degrees / 2 * Math.PI / HalfTurnDegrees);
        }
    }
}
