using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;

namespace ShallowWater.Unity.Map
{
    public static class BoatLettering
    {
        public static IReadOnlyDictionary<string, PaintedBoard> ReadIfPresent()
        {
            var isPresent = OptionalLayer.IsPresent(MapLayers.BoatLettering);
            if (!isPresent) return new Dictionary<string, PaintedBoard>();
            var lettered = MapFiles.Layer<BoatLetteringsRecord>(MapLayers.BoatLettering);
            return lettered.boats.ToDictionary(boat => boat.name, boat => boat.lettering.ToBoard());
        }
    }
}
