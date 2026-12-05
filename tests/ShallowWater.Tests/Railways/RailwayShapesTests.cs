using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public sealed class RailwayShapesTests
    {
        private const double Tolerance = 0.001;
        private const double WellClearOfTheBridgeMetres = 60;

        private static RailwayShapes ShapesAt(double levelMetres)
        {
            return RailwayShapes.Of(Lines.WorksAt(levelMetres));
        }

        [Test]
        public void EmbankmentStandsOnTheGround()
        {
            var bank = ShapesAt(Lines.HighBankMetres).Standing(Surface.Grass);
            Assert.That(bank.Points.Min(point => point.Height), Is.EqualTo(Heights.GroundMetres).Within(Tolerance));
        }

        [Test]
        public void EmbankmentLeavesTheGroundWhole()
        {
            var shapes = ShapesAt(Lines.HighBankMetres);
            Assert.That(shapes.OpensTheGround, Is.False);
        }

        [Test]
        public void CuttingOpensTheGround()
        {
            var shapes = ShapesAt(Lines.DeepCuttingMetres);
            Assert.That(shapes.OpensTheGround, Is.True);
            var track = shapes.InTheCutting(Surface.Railway);
            Assert.That(track.Points.All(point => point.Height < Heights.GroundMetres), Is.True);
        }

        [Test]
        public void BankStopsForTheRoad()
        {
            var bank = ShapesAt(Lines.HighBankMetres).Standing(Surface.Grass);
            var underTheBridge = bank.Points.Where(point => System.Math.Abs(point.North - Lines.RoadCrossesAtNorth) < Lines.RoadHalfWidthMetres);
            Assert.That(underTheBridge, Is.Empty);
        }

        [Test]
        public void TrackCarriesOverTheBridge()
        {
            var track = ShapesAt(Lines.HighBankMetres).Standing(Surface.Railway);
            var onTheBridge = track.Points.Where(point => System.Math.Abs(point.North - Lines.RoadCrossesAtNorth) < Lines.RoadHalfWidthMetres);
            Assert.That(onTheBridge.Any(), Is.True);
        }

        [Test]
        public void ParapetsStandAboveTheRails()
        {
            var railway = Lines.RunningNorthAt(Lines.HighBankMetres);
            var coping = ShapesAt(Lines.HighBankMetres).Standing(Surface.Dressing);
            Assert.That(coping.Points.Max(point => point.Height), Is.GreaterThan(railway.RailMetresAt(Lines.RoadCrossesAtNorth)));
        }

        [Test]
        public void ParapetsStandOnTheGround()
        {
            var parapets = ShapesAt(Lines.DeepCuttingMetres).Standing(Surface.Brickwork);
            Assert.That(parapets.Points.Min(point => point.Height), Is.EqualTo(Heights.GroundMetres).Within(Tolerance));
            Assert.That(parapets.Points.All(point => System.Math.Abs(point.North - Lines.RoadCrossesAtNorth) < WellClearOfTheBridgeMetres), Is.True);
        }
    }
}
