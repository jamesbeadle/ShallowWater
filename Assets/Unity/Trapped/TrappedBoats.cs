using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Helm;
using UnityEngine;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Unity.Trapped
{
    public static class TrappedBoats
    {
        public static void Moor(CanalPound pound, GameObject passingBoat)
        {
            var helm = passingBoat.GetComponent<BoatController>();
            var fleet = TrappedFleet.LaidAlong(pound);
            var yard = new TrappedBoatYard(pound, helm);
            var boats = fleet.Boats;
            for (var order = 0; order < boats.Count; order++) yard.Moor(boats[order], Liveries.Of(boats[order].Owner, order));
            helm.Among(fleet);
        }
    }
}
