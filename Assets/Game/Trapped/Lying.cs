using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class Lying
    {
        private const double OffTheBankMetres = 0.3;
        private const double ChordReachMetres = 8;
        private const double BetweenTheHullsMetres = 0.12;
        private const double SideStationMetres = 4.25;

        public static BoatMotion Against(BerthSlot slot, CanalPound pound)
        {
            var fromTheCentreline = pound.HalfWidth - BoatSize.BeamMetres / 2 - OffTheBankMetres;
            var across = PoundLimits.TowpathSide * fromTheCentreline;
            var ahead = pound.GroundPointAt(new WaterPosition(slot.Along + slot.Heading * ChordReachMetres, across));
            var astern = pound.GroundPointAt(new WaterPosition(slot.Along - slot.Heading * ChordReachMetres, across));
            var alongTheBank = ahead - astern;
            var hull = new BoatMotion(pound.GroundPointAt(new WaterPosition(slot.Along, across)), alongTheBank.Bearing);
            hull.Shift(hull.Starboard * (slot.WaterSide * TooCloseBy(hull, slot, pound)));
            return hull;
        }

        public static BoatMotion Abreast(BoatMotion inside, double waterSide)
        {
            var abeam = inside.Starboard * (waterSide * (BoatSize.BeamMetres + BetweenTheHullsMetres));
            return new BoatMotion(inside.Position + abeam, inside.Bearing);
        }

        private static double TooCloseBy(BoatMotion hull, BerthSlot slot, CanalPound pound)
        {
            var quarter = HullOutline.SternQuarter;
            var shoulder = HullOutline.BowShoulder;
            var stations = Hull.Stations(quarter.Ahead, shoulder.Ahead, SideStationMetres);
            var nearestTheBank = stations.Max(along => TowardsTheTowpath(hull, BankSideAt(along, slot), pound));
            return nearestTheBank - (pound.HalfWidth - OffTheBankMetres);
        }

        private static HullPoint BankSideAt(double along, BerthSlot slot)
        {
            return new HullPoint(along, -slot.WaterSide * Hull.HalfBeamAt(along));
        }

        private static double TowardsTheTowpath(BoatMotion hull, HullPoint point, CanalPound pound)
        {
            var water = pound.WaterPositionAt(hull.PointOf(point));
            return PoundLimits.TowpathSide * water.Across;
        }
    }
}
