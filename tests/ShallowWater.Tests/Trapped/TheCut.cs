using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using ShallowWater.Game.Ground;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Tests
{
    public static class TheCut
    {
        private const string MapFolder = "Assets/StreamingAssets/map";
        private const string PoundFile = "pound.json";
        private const string Lines = "lines";
        private const string Points = "points";
        private const int EastAndNorth = 2;

        public static CanalPound Surveyed()
        {
            using var map = JsonDocument.Parse(File.ReadAllText(MapFile(PoundFile)));
            var line = map.RootElement.GetProperty(Lines).EnumerateArray().First();
            var flat = line.GetProperty(Points).EnumerateArray().Select(number => number.GetDouble()).ToArray();
            var places = Enumerable.Range(0, flat.Length / EastAndNorth).Select(place => PlaceAt(flat, place));
            return CanalPound.HuddlesfordToFazeley(new GroundLine(places));
        }

        public static string MapFile(string fileName)
        {
            return Path.Combine(MapFolderPath(), fileName);
        }

        private static GroundPoint PlaceAt(double[] flat, int place)
        {
            return new GroundPoint(flat[place * EastAndNorth], flat[place * EastAndNorth + 1]);
        }

        private static string MapFolderPath()
        {
            var context = TestContext.CurrentContext;
            var folder = new DirectoryInfo(context.TestDirectory);
            while (!HoldsTheMap(folder)) folder = folder.Parent;
            return Path.Combine(folder.FullName, MapFolder);
        }

        private static bool HoldsTheMap(DirectoryInfo folder)
        {
            var mapFolder = Path.Combine(folder.FullName, MapFolder);
            return Directory.Exists(mapFolder);
        }
    }
}
