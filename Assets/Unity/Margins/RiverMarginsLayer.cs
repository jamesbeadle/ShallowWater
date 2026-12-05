using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Woods;
using ShallowWater.Unity.Looks;
using ShallowWater.Unity.Map;

namespace ShallowWater.Unity.Margins
{
    public static class RiverMarginsLayer
    {
        private const string LayerName = "River margins";
        private static readonly string[] CrossingLayers = { MapLayers.Roads, MapLayers.Railway, MapLayers.Canal, MapLayers.Pound };

        public static IReadOnlyList<Tree> Grow(RiverSystem rivers)
        {
            var crossers = CrossingLayers.SelectMany(MapLines.ReadIfPresent).ToList();
            var banks = RiverBanks.Of(rivers, crossers);
            var tufts = banks.SelectMany(bank => MarginPlanting.Along(bank, bank.Habits, bank.GrowthAt));
            Gatherings.Of(LayerName, ReedBeds.Grown(tufts, RiverFinishes.For));
            var woods = MapAreas.ReadIfPresent(MapLayers.Woods);
            return banks.SelectMany(bank => WatersideTrees.Along(bank, woods, bank.GrowthAt)).ToList();
        }
    }
}
