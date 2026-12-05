using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Bridges
{
    public static class BridgeFootings
    {
        public static IReadOnlyList<GroundRing> Of(CanalPound pound, IEnumerable<BridgeSite> sites)
        {
            return sites.SelectMany(site => Of(site, new BridgeFrame(pound, site.Along))).ToList();
        }

        private static IEnumerable<GroundRing> Of(BridgeSite site, BridgeFrame frame)
        {
            yield return Footing(site, frame, BridgeForm.TowpathWallAcrossMetres, WallStations.TowardsTheTowpath);
            yield return Footing(site, frame, BridgeForm.OffsideWallAcrossMetres, WallStations.TowardsTheOffside);
        }

        private static GroundRing Footing(BridgeSite site, BridgeFrame frame, double wallAcross, double end)
        {
            var reach = site.BarrelHalfLengthMetres + BridgeForm.WingSplayMetres;
            var pierAcross = BridgeForm.CrownAcrossMetres + end * BridgeForm.PiersStandMetres;
            var atTheWall = new[] { frame.On(-reach, wallAcross), frame.On(reach, wallAcross) };
            var atThePier = new[] { frame.On(reach, pierAcross), frame.On(-reach, pierAcross) };
            return new GroundRing(atTheWall.Concat(atThePier));
        }
    }
}
