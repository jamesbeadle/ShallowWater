using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Roads;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public static class BridgeSites
    {
        public static IReadOnlyList<BridgeSite> On(CanalPound pound, IEnumerable<BridgeEntry> register, IReadOnlyList<Road> roads)
        {
            return register.Select(entry => Sited(pound, entry, roads)).ToList();
        }

        public static void TakeOver(IReadOnlyList<Road> roads, IEnumerable<BridgeSite> sites)
        {
            foreach (var site in sites.Where(site => site.CarriesARoad))
            {
                var road = roads[site.Road.Index];
                road.LeaveToABridge(site.CarriedSpan);
            }
        }

        private static BridgeSite Sited(CanalPound pound, BridgeEntry entry, IReadOnlyList<Road> roads)
        {
            var along = pound.WaterPositionAt(entry.Place).Along;
            if (!entry.CarriesARoad) return new BridgeSite(entry, along, null, 0);
            var road = roads[entry.RoadIndex];
            var crossing = road.Centreline.NearestWithin(entry.Place, road.Whole);
            return new BridgeSite(entry, along, road, crossing.Along);
        }
    }
}
