using ShallowWater.Game.Obstructions;
using ShallowWater.Game.Pound;
using ShallowWater.Unity.Map;

namespace ShallowWater.Unity.World
{
    public static class HuddlesfordPlanks
    {
        private const string Name = "Huddlesford stop-planks";

        public static void Drop(Pound pound)
        {
            Gatherings.Of(Name, Solidity.Hardened(ShapeMeshes.BuildEach(Name, StopNarrows.Planked(pound))));
        }
    }
}
