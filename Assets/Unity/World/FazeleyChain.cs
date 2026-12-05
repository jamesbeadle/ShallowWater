using ShallowWater.Game.Ground;
using ShallowWater.Game.Obstructions;
using ShallowWater.Game.Pound;
using ShallowWater.Unity.Map;

namespace ShallowWater.Unity.World
{
    public static class FazeleyChain
    {
        private const string Name = "Fazeley chain";
        private const double IntoTheArmMetres = 25;

        public static void Hang()
        {
            if (!MapFiles.Has(MapLayers.Canal)) return;
            var junction = LandmarkPlaces.Of(Landmark.FazeleyJunction);
            var arm = new Centreline(CanalArms.StartingNearest(MapLines.Read(MapLayers.Canal), junction));
            var chain = ChainAcross.Hung(CutFrame.Across(arm, IntoTheArmMetres));
            Gatherings.Of(Name, Solidity.Hardened(ShapeMeshes.BuildEach(Name, chain)));
        }
    }
}
