using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Roads;

namespace ShallowWater.Unity.Map
{
    public static class BridgesLayer
    {
        private const string LayerName = "Bridges";

        public static IReadOnlyList<BridgeSite> On(Pound pound, IReadOnlyList<Road> roads)
        {
            if (!OptionalLayer.IsPresent(MapLayers.Bridges)) return new List<BridgeSite>();
            var register = MapFiles.Layer<BridgesRecord>(MapLayers.Bridges);
            return BridgeSites.On(pound, register.bridges.Select(record => record.ToEntry()), roads);
        }

        public static void NarrowThePound(Pound pound)
        {
            pound.NarrowAt(Standing(pound).Select(site => site.Neck));
        }

        public static void Raise(Pound pound)
        {
            Gatherings.Of(LayerName, Solidity.Hardened(ShapeMeshes.BuildEach(LayerName, BridgeShapes.Of(pound, Standing(pound)))));
        }

        public static IReadOnlyList<GroundRing> Footings(Pound pound)
        {
            return BridgeFootings.Of(pound, Standing(pound));
        }

        public static IReadOnlyList<GroundLine> Approaches(Pound pound)
        {
            return BridgeApproaches.Of(pound, Standing(pound));
        }

        private static IReadOnlyList<BridgeSite> Standing(Pound pound)
        {
            return On(pound, RoadsLayer.OnTheMap());
        }
    }
}
