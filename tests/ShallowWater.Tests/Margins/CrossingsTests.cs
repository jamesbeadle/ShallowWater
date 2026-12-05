using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;

namespace ShallowWater.Tests
{
    public sealed class CrossingsTests
    {
        private const double ClearMetres = 12;
        private const double WellAwayMetres = 200;
        private const double LandingAlong = 900;

        private static Crossings Of(GroundLine road)
        {
            var cut = WindingCut.Pound;
            return Crossings.Of(cut.Line, new[] { road });
        }

        [Test]
        public void ARoadAcrossIsFound()
        {
            Assert.That(Of(WindingCut.RoadAcross).IsWithin(WindingCut.RoadAlong, ClearMetres), Is.True);
        }

        [Test]
        public void TheBankBeyondIsFree()
        {
            Assert.That(Of(WindingCut.RoadAcross).IsWithin(WindingCut.RoadAlong + WellAwayMetres, ClearMetres), Is.False);
        }

        [Test]
        public void FarRoadsAreIgnored()
        {
            Assert.That(Of(WindingCut.RoadFarOff).IsWithin(WindingCut.RoadAlong, ClearMetres), Is.False);
        }

        [Test]
        public void ALandingIsKeptClear()
        {
            var crossings = Of(WindingCut.RoadFarOff);
            crossings.AddLanding(LandingAlong);
            Assert.That(crossings.IsWithin(LandingAlong, ClearMetres), Is.True);
        }
    }
}
