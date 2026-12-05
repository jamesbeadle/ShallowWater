using ShallowWater.Game.Ground;

namespace ShallowWater.Unity.Map
{
    public static class InnsLayer
    {
        private const string LayerName = "Inns";

        public static void Raise()
        {
            var sites = InnSites.ReadIfPresent();
            Solidity.Hardened(ShapeMeshes.BuildEach(LayerName, Inns.Raised(sites)));
        }
    }
}
