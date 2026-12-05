using System;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Ground;

namespace ShallowWater.Unity.Map
{
    [Serializable]
    public sealed class BridgesRecord
    {
        public BridgeRecord[] bridges;
    }

    [Serializable]
    public sealed class BridgeRecord
    {
        public string name;
        public int number;
        public int road;
        public float east;
        public float north;
        public bool isLimewashed;

        public BridgeEntry ToEntry()
        {
            return new BridgeEntry(name, number, new GroundPoint(east, north), road, isLimewashed);
        }
    }
}
