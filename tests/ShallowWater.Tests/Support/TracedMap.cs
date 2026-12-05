using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Roads;

namespace ShallowWater.Tests
{
    public static class TracedMap
    {
        private const string MapFolder = "Assets/StreamingAssets/map";
        private const int CoordinatesPerPoint = 2;

        public static Pound Pound()
        {
            var pound = ShallowWater.Game.Pound.Pound.HuddlesfordToFazeley(Lines("pound").First().Line);
            pound.NarrowAt(SitesOn(pound, Roads()).Select(site => site.Neck));
            return pound;
        }

        public static IReadOnlyList<BridgeSite> Bridges(Pound pound)
        {
            var roads = Roads();
            var sites = SitesOn(pound, roads);
            BridgeSites.TakeOver(roads, sites);
            return sites;
        }

        public static List<Road> Roads()
        {
            var roads = new List<Road>();
            foreach (var traced in Lines("roads").Where(traced => traced.Line.IsDrawable)) roads.Add(new Road(traced.Line, RoadClasses.For(traced.Kind), roads.Count));
            return roads;
        }

        private static IReadOnlyList<BridgeSite> SitesOn(Pound pound, List<Road> roads)
        {
            using var document = JsonDocument.Parse(File.ReadAllText(PathOf("bridges")));
            var entries = document.RootElement.GetProperty("bridges").EnumerateArray().Select(Entry).ToList();
            return BridgeSites.On(pound, entries, roads);
        }

        private static BridgeEntry Entry(JsonElement record)
        {
            var place = new GroundPoint(record.GetProperty("east").GetDouble(), record.GetProperty("north").GetDouble());
            var name = record.GetProperty("name").GetString();
            return new BridgeEntry(name, record.GetProperty("number").GetInt32(), place, record.GetProperty("road").GetInt32(), record.GetProperty("isLimewashed").GetBoolean());
        }

        private static List<(string Kind, GroundLine Line)> Lines(string layer)
        {
            using var document = JsonDocument.Parse(File.ReadAllText(PathOf(layer)));
            return document.RootElement.GetProperty("lines").EnumerateArray().Select(Traced).ToList();
        }

        private static (string Kind, GroundLine Line) Traced(JsonElement record)
        {
            var flat = record.GetProperty("points").EnumerateArray().Select(value => value.GetDouble()).ToList();
            var points = Enumerable.Range(0, flat.Count / CoordinatesPerPoint).Select(index => new GroundPoint(flat[index * CoordinatesPerPoint], flat[index * CoordinatesPerPoint + 1]));
            return (record.GetProperty("kind").GetString(), new GroundLine(points));
        }

        private static string PathOf(string layer)
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(folder.FullName, MapFolder))) folder = folder.Parent;
            return Path.Combine(folder.FullName, MapFolder, layer + ".json");
        }
    }
}
