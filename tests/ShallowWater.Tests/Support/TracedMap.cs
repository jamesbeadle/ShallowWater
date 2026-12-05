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
        private const string RoadsFile = "roads.json";
        private const string BridgesFile = "bridges.json";
        private const int CoordinatesPerPoint = 2;

        public static Pound Pound()
        {
            var pound = TheCut.Surveyed();
            pound.NarrowAt(SitesOn(pound).Select(site => site.Neck));
            return pound;
        }

        public static IReadOnlyList<BridgeSite> Bridges(Pound pound)
        {
            var sites = SitesOn(pound);
            BridgeSites.TakeTheirRoads(sites);
            return sites;
        }

        private static IReadOnlyList<BridgeSite> SitesOn(Pound pound)
        {
            using var register = JsonDocument.Parse(File.ReadAllText(TheCut.MapFile(BridgesFile)));
            var entries = register.RootElement.GetProperty("bridges").EnumerateArray().Select(Entry).ToList();
            return BridgeSites.On(pound, entries, Roads());
        }

        private static List<Road> Roads()
        {
            using var traced = JsonDocument.Parse(File.ReadAllText(TheCut.MapFile(RoadsFile)));
            var roads = new List<Road>();
            foreach (var record in traced.RootElement.GetProperty("lines").EnumerateArray()) AddRoad(roads, record);
            return roads;
        }

        private static void AddRoad(List<Road> roads, JsonElement record)
        {
            var line = LineOf(record);
            if (!line.IsDrawable) return;
            var kind = record.GetProperty("kind").GetString();
            roads.Add(new Road(line, RoadClasses.For(kind), roads.Count));
        }

        private static BridgeEntry Entry(JsonElement record)
        {
            var place = new GroundPoint(record.GetProperty("east").GetDouble(), record.GetProperty("north").GetDouble());
            var name = record.GetProperty("name").GetString();
            var number = record.GetProperty("number").GetInt32();
            var road = record.GetProperty("road").GetInt32();
            return new BridgeEntry(name, number, place, road, record.GetProperty("isLimewashed").GetBoolean());
        }

        private static GroundLine LineOf(JsonElement record)
        {
            var flat = record.GetProperty("points").EnumerateArray().Select(value => value.GetDouble()).ToList();
            var points = Enumerable.Range(0, flat.Count / CoordinatesPerPoint);
            return new GroundLine(points.Select(point => new GroundPoint(flat[point * CoordinatesPerPoint], flat[point * CoordinatesPerPoint + 1])));
        }
    }
}
