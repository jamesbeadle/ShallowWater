using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class HullContact
    {
        private const double KnockShare = 0.3;
        private const double Reversed = -1;

        public static void Keep(BoatMotion boat, IReadOnlyList<MooredBoat> fleet)
        {
            foreach (var moored in fleet) KeepOff(boat, moored);
        }

        private static void KeepOff(BoatMotion boat, MooredBoat moored)
        {
            var hull = moored.Hull;
            var isAlongside = hull.Position.DistanceTo(boat.Position) < BoatSize.LengthMetres;
            if (!isAlongside) return;
            var pushes = HerPointsIn(boat, moored).Concat(TheirPointsIn(boat, hull)).ToList();
            if (!pushes.Any()) return;
            moored.Knock(boat.Velocity.Dot(hull.Heading) * KnockShare);
            foreach (var push in pushes) boat.Strike(push.Offset, push.Away);
            boat.Shift(GroundPoint.MeanOf(pushes.Select(push => push.Correction).ToList()));
        }

        private static IEnumerable<BankPush> HerPointsIn(BoatMotion boat, MooredBoat moored)
        {
            var hull = moored.Hull;
            foreach (var point in HullOutline.Points)
            {
                var place = boat.PointOf(point);
                var inside = HullPoint.On(hull, place);
                if (!HullPlan.IsOver(inside)) continue;
                var wayOut = HullPlan.WayOut(inside, moored.WaterSide);
                yield return new BankPush(place - boat.Position, OnTheGround(hull, wayOut));
            }
        }

        private static IEnumerable<BankPush> TheirPointsIn(BoatMotion boat, BoatMotion hull)
        {
            foreach (var point in HullOutline.Points)
            {
                var place = hull.PointOf(point);
                var inside = HullPoint.On(boat, place);
                if (!HullPlan.IsOver(inside)) continue;
                var wayOut = HullPlan.WayOut(inside, HullPlan.NearerSideOf(inside));
                yield return new BankPush(place - boat.Position, OnTheGround(boat, wayOut) * Reversed);
            }
        }

        private static GroundPoint OnTheGround(BoatMotion hull, HullPoint aboard)
        {
            return hull.Heading * aboard.Ahead + hull.Starboard * aboard.ToStarboard;
        }
    }
}
