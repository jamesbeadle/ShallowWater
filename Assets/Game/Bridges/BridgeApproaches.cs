using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public static class BridgeApproaches
    {
        public const double EmbankmentReachMetres = 10;

        public static IReadOnlyList<GroundLine> Of(CanalPound pound, IEnumerable<BridgeSite> sites)
        {
            return sites.Select(site => DeckLine.Over(site, new BridgeFrame(pound, site.Along)).Centreline).ToList();
        }
    }
}
