using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;

namespace ShallowWater.Unity.Map
{
    public static class InnSites
    {
        public static IReadOnlyList<InnSite> ReadIfPresent()
        {
            var arePresent = OptionalLayer.IsPresent(MapLayers.Inns) && OptionalLayer.IsPresent(MapLayers.InnSigns);
            return arePresent ? Read() : new List<InnSite>();
        }

        private static List<InnSite> Read()
        {
            var inns = MapFiles.Layer<InnsRecord>(MapLayers.Inns);
            var painted = MapFiles.Layer<InnSignsRecord>(MapLayers.InnSigns);
            var signs = painted.signs.ToDictionary(sign => sign.name);
            return inns.areas.Where(inn => signs.ContainsKey(inn.name)).Select(inn => inn.ToSite(signs[inn.name])).ToList();
        }
    }
}
