using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Unity.Map
{
    [Serializable]
    public sealed class FarmsRecord
    {
        public FarmRecord[] farms;
    }

    [Serializable]
    public sealed class FarmRecord
    {
        public string name;
        public float[] outline;
        public string yard;
        public string barn;
        public string house;
        public bool hasDutchBarn;

        public Steading ToSteading()
        {
            var plot = Row.Of(new GroundRing(FlatPoints.Read(outline)));
            return new Steading(name, plot, SteadingKind.Read(yard, barn, house, hasDutchBarn));
        }
    }
}
