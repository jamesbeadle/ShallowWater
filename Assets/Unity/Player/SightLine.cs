using ShallowWater.Game.Guns;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public static class SightLine
    {
        public static Flight Reach(Flight flight)
        {
            var from = WorldVectors.Of(flight.From);
            var along = WorldVectors.Of(flight.Stretch);
            var isStopped = Physics.Raycast(from, along, out var stop, (float)flight.LengthMetres);
            return isStopped ? flight.Reaching(stop.distance) : flight;
        }
    }
}
