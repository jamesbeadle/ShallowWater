using ShallowWater.Game.Locks;
using ShallowWater.Game.Pound;
using ShallowWater.Unity.Map;

namespace ShallowWater.Unity.World
{
    public static class GlascoteLock
    {
        private const string Name = "Glascote lock";

        public static void CloseItsBottomGates(Pound pound)
        {
            Gatherings.Of(Name, Solidity.Hardened(ShapeMeshes.BuildEach(Name, LockShapes.Of(pound))));
        }
    }
}
