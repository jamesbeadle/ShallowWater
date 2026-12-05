using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;

namespace ShallowWater.Game.Rivers
{
    public static class RiverBanks
    {
        public static List<RiverBank> Of(RiverSystem system, IReadOnlyList<GroundLine> crossers)
        {
            var banks = new List<RiverBank>();
            foreach (var reach in system.Reaches)
            {
                var water = reach.Water;
                var crossings = Crossings.Of(water.Line, crossers);
                banks.Add(new RiverBank(reach, RiverSection.LeftSide, crossings));
                banks.Add(new RiverBank(reach, RiverSection.RightSide, crossings));
            }
            return banks;
        }
    }
}
