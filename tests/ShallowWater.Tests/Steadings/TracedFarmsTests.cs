using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Tests
{
    public sealed class TracedFarmsTests
    {
        private const string FarmsFile = "farms.json";
        private const string Farms = "farms";
        private const int FarmsOnTheSheet = 12;
        private const int EastAndNorth = 2;
        private const double Tolerance = 0.2;

        [Test]
        public void EveryTracedFarmIsRaised()
        {
            var steadings = Traced();
            var raised = Farmsteads.Raised(steadings);
            Assert.That(steadings.Count, Is.EqualTo(FarmsOnTheSheet));
            Assert.That(StraightCut.PointsOf(raised).Any(), Is.True);
        }

        [Test]
        public void PlotsKeepTheirTracedSize()
        {
            var plots = Traced().Select(steading => steading.Plot).ToList();
            Assert.That(plots.Select(plot => plot.LengthMetres), Is.All.EqualTo(Steading.FrontageMetres).Within(Tolerance));
            Assert.That(plots.Select(plot => plot.DepthMetres), Is.All.EqualTo(Steading.DepthMetres).Within(Tolerance));
        }

        [Test]
        public void FarmsKeepOffTheWater()
        {
            var pound = TheCut.Surveyed();
            var line = pound.Line;
            var corners = Traced().SelectMany(Homestead.FootingCorners);
            Assert.That(corners.Min(corner => line.DistanceTo(corner)), Is.GreaterThan(pound.HalfWidth));
        }

        private static List<Steading> Traced()
        {
            using var map = JsonDocument.Parse(File.ReadAllText(Path.Combine(TheCut.MapFolderPath(), FarmsFile)));
            return map.RootElement.GetProperty(Farms).EnumerateArray().Select(Read).ToList();
        }

        private static Steading Read(JsonElement farm)
        {
            var flat = farm.GetProperty("outline").EnumerateArray().Select(number => number.GetDouble()).ToArray();
            var corners = Enumerable.Range(0, flat.Length / EastAndNorth).Select(corner => CornerAt(flat, corner));
            var kind = SteadingKind.Read(Word(farm, "yard"), Word(farm, "barn"), Word(farm, "house"), farm.GetProperty("hasDutchBarn").GetBoolean());
            return new Steading(Word(farm, "name"), Row.Of(new GroundRing(corners)), kind);
        }

        private static GroundPoint CornerAt(double[] flat, int corner)
        {
            return new GroundPoint(flat[corner * EastAndNorth], flat[corner * EastAndNorth + 1]);
        }

        private static string Word(JsonElement farm, string property)
        {
            return farm.GetProperty(property).GetString();
        }
    }
}
