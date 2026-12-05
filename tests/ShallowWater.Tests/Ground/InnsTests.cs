using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class InnsTests
    {
        private const int CornersOfATriangle = 3;
        private const int FacesOfAHangingBoard = 2;
        private const int HouseAlone = 1;
        private const int RangeAndTwoYardWalls = 3;

        [Test]
        public void BoardIsPaintedBothSides()
        {
            var raised = Inns.Raised(new[] { OldInn.WithoutAYard() });
            var picture = raised.BySurface[Surface.SignGold];
            var corners = picture.Triangles;
            Assert.That(corners.Count, Is.EqualTo(FacesOfAHangingBoard * CornersOfATriangle));
        }

        [Test]
        public void NameIsPaintedOnce()
        {
            var raised = Inns.Raised(new[] { OldInn.WithoutAYard() });
            var lettering = raised.BySurface[Surface.SignCream];
            var corners = lettering.Triangles;
            Assert.That(corners.Count, Is.EqualTo(CornersOfATriangle));
        }

        [Test]
        public void NameSitsWithinTheFront()
        {
            var raised = Inns.Raised(new[] { OldInn.WithoutAYard() });
            var lettering = raised.BySurface[Surface.SignCream];
            var gable = (OldInn.PlotLengthMetres - OldInn.FrontageMetres) / 2;
            Assert.That(lettering.Points.Min(point => point.East), Is.GreaterThan(gable));
            Assert.That(lettering.Points.Max(point => point.East), Is.LessThan(OldInn.PlotLengthMetres - gable));
        }

        [Test]
        public void YardlessInnStandsAlone()
        {
            var footings = Inns.Footings(new[] { OldInn.WithoutAYard() });
            Assert.That(footings.Count(), Is.EqualTo(HouseAlone));
        }

        [Test]
        public void YardAddsRangeAndWalls()
        {
            var footings = Inns.Footings(new[] { OldInn.WithAYard() });
            Assert.That(footings.Count(), Is.EqualTo(HouseAlone + RangeAndTwoYardWalls));
        }

        [Test]
        public void RangeStandsBehindTheInn()
        {
            var footings = Inns.Footings(new[] { OldInn.WithAYard() }).ToList();
            var house = footings.First();
            var range = footings[HouseAlone];
            Assert.That(range.North, Is.LessThan(house.South));
        }
    }
}
