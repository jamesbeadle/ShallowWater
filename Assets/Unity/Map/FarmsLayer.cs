using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Farmyard;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Roads;
using ShallowWater.Game.Steadings;

namespace ShallowWater.Unity.Map
{
    public static class FarmsLayer
    {
        private const string LayerName = "Farms";

        public static void Raise()
        {
            Solidity.Hardened(ShapeMeshes.BuildEach(LayerName, Farmsteads.Raised(OnTheMap())));
        }

        public static List<Steading> OnTheMap()
        {
            if (!OptionalLayer.IsPresent(MapLayers.Farms)) return new List<Steading>();
            var layer = MapFiles.Layer<FarmsRecord>(MapLayers.Farms);
            return layer.farms.Select(farm => farm.ToSteading()).ToList();
        }

        public static IEnumerable<GroundRing> Footings()
        {
            return Farmsteads.Footings(OnTheMap());
        }

        public static void KeepTheHedgesOff(KeptClear keptClear, Pound pound)
        {
            Farmsteads.KeepClear(keptClear, HomeFarm.Among(OnTheMap(), pound));
        }

        public static void OpenTheDrives(RoadsideClearings clearings, Pound pound)
        {
            foreach (var drive in Farmsteads.Drives(HomeFarm.Among(OnTheMap(), pound))) clearings.ClearAroundADrive(drive);
        }
    }
}
