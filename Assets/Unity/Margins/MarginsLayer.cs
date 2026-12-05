using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Farmyard;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Woods;
using ShallowWater.Unity.Map;

namespace ShallowWater.Unity.Margins
{
    public static class MarginsLayer
    {
        private const string LayerName = "Margins";
        private static readonly string[] CrossingLayers = { MapLayers.Roads, MapLayers.Railway, MapLayers.River, MapLayers.Canal };

        public static IReadOnlyList<Tree> Grow(Pound pound, Farmyard yard)
        {
            var crossings = Crossings.Of(pound.Line, CrossingLayers.SelectMany(MapLines.ReadIfPresent));
            var landing = pound.WaterPositionAt(yard.Gate);
            crossings.AddLanding(landing.Along);
            var offside = new Offside(pound, crossings);
            Gatherings.Of(LayerName, ReedBeds.Grown(MarginPlanting.Along(offside)));
            return WatersideTrees.Along(offside, MapAreas.ReadIfPresent(MapLayers.Woods));
        }
    }
}
