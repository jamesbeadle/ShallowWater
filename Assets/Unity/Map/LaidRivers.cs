using System.Collections.Generic;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Walking;

namespace ShallowWater.Unity.Map
{
    public sealed class LaidRivers
    {
        public LaidRivers(RiverSystem system, IReadOnlyList<Footbridge> footbridges)
        {
            Waters = system;
            Footbridges = footbridges;
        }

        public RiverSystem Waters { get; }
        public IReadOnlyList<Footbridge> Footbridges { get; }

        public void BarTheBrooks(WaterLines water)
        {
            BrookBarriers.AddTo(water, Waters, Footbridges);
        }
    }
}
