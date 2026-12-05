using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Trapped;

namespace ShallowWater.Tests
{
    public sealed class CabinLetteringTests
    {
        private const string LetteringFile = "boat-lettering.json";
        private const string Boats = "boats";
        private const string Name = "name";
        private const string Lettering = "lettering";
        private const string Patches = "patches";
        private const string Paint = "paint";
        private const string Coat = "coat";
        private const string Triangles = "triangles";
        private const string Width = "widthMetres";
        private const string Height = "heightMetres";
        private const double ProudMetres = 0.02;

        private Dictionary<string, PaintedBoard> lettered;

        [OneTimeSetUp]
        public void ReadTheLettering()
        {
            using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(TheCut.MapFolderPath(), LetteringFile)));
            var boats = file.RootElement.GetProperty(Boats).EnumerateArray();
            lettered = boats.ToDictionary(boat => boat.GetProperty(Name).GetString(), boat => BoardOf(boat.GetProperty(Lettering)));
        }

        private static PaintedBoard BoardOf(JsonElement board)
        {
            var patches = board.GetProperty(Patches).EnumerateArray().Select(PatchOf).ToList();
            return new PaintedBoard(board.GetProperty(Width).GetDouble(), board.GetProperty(Height).GetDouble(), patches);
        }

        private static PaintedPatch PatchOf(JsonElement patch)
        {
            var triangles = patch.GetProperty(Triangles).EnumerateArray().Select(number => number.GetDouble()).ToList();
            return new PaintedPatch(Enum.Parse<Surface>(patch.GetProperty(Paint).GetString()), patch.GetProperty(Coat).GetInt32(), triangles);
        }

        private List<WorldPoint> PaintedPoints()
        {
            var painted = lettered.Values.Select(CabinLettering.On);
            var shapes = painted.SelectMany(surfaces => surfaces.BySurface).Select(surface => surface.Value);
            return shapes.SelectMany(shape => shape.Points).ToList();
        }

        [Test]
        public void EveryTrappedBoatIsLettered()
        {
            var berths = TrappedBerths.All;
            var names = berths.Select(berth => berth.Craft).Concat(berths.Where(berth => berth.HasAButtyAbreast).Select(berth => berth.Butty)).Select(craft => craft.Name);
            foreach (var name in names) Assert.That(lettered.ContainsKey(name), Is.True, name);
        }

        [Test]
        public void LetteringKeepsToThePanel()
        {
            var points = PaintedPoints();
            Assert.That(points.Min(point => point.North), Is.GreaterThan(SparrowForm.CabinBackAlong + SparrowForm.PanelInsetMetres));
            Assert.That(points.Max(point => point.North), Is.LessThan(SparrowForm.EngineRoomAlong - SparrowForm.PanelInsetMetres));
            Assert.That(points.Min(point => point.Height), Is.GreaterThan(SparrowForm.PanelFootMetres));
            Assert.That(points.Max(point => point.Height), Is.LessThan(SparrowForm.PanelTopMetres));
        }

        [Test]
        public void LetteringLiesOnThePaintwork()
        {
            foreach (var point in PaintedPoints())
            {
                var across = Math.Abs(point.East);
                Assert.That(across, Is.LessThan(SparrowForm.CabinFootHalfWidthMetres + ProudMetres));
                Assert.That(across, Is.GreaterThan(SparrowForm.CabinTopHalfWidthMetres));
            }
        }
    }
}
