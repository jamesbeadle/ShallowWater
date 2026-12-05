using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Farmyard;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Walking;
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
            var offside = Offside(pound, yard);
            var towpathSide = Bank.TowpathSide(pound, CrossingsOf(pound));
            var tufts = MarginPlanting.Along(offside).Concat(MarginPlanting.BesideThePath(towpathSide));
            Gatherings.Of(LayerName, ReedBeds.Grown(tufts));
            return WatersideTrees.Along(offside, MapAreas.ReadIfPresent(MapLayers.Woods));
        }

        public static IEnumerable<Hedge> Thickets(Pound pound, Farmyard yard)
        {
            return ReedThickets.Along(Offside(pound, yard));
        }

        private static Bank Offside(Pound pound, Farmyard yard)
        {
            var crossings = CrossingsOf(pound);
            var landing = pound.WaterPositionAt(yard.Gate);
            crossings.AddLanding(landing.Along);
            return Bank.Offside(pound, crossings);
        }

        private static Crossings CrossingsOf(Pound pound)
        {
            return Crossings.Of(pound.Line, CrossingLayers.SelectMany(MapLines.ReadIfPresent));
        }
    }
}
