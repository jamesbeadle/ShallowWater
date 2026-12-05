using System.Linq;
using ShallowWater.Game.Bridges;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Pound;
using UnityEngine;

namespace ShallowWater.Unity.Map
{
    public static class FieldsLayer
    {
        private const string FieldsName = "Fields";
        private const string HedgerowsName = "Hedgerows";

        public static Countryside Lay(Pound pound)
        {
            var unfarmed = MapAreas.ReadIfPresent(MapLayers.Woods).Concat(MapAreas.ReadIfPresent(MapLayers.Villages));
            var rivers = RiversLayer.OnTheMap().Where(water => water.IsARiver).Select(water => water.Line);
            var farmland = new Farmland(pound.Line, rivers, KeptClearOf(pound), unfarmed);
            var plan = FieldPlan.Of(farmland);
            var shapes = CountrysideShapes.Of(plan, farmland);
            var fields = Gatherings.Of(FieldsName, Solidity.Hardened(ShapeMeshes.BuildEach(FieldsName, shapes.Fields)));
            var hedgerows = shapes.HedgerowTiles.SelectMany(tile => ShapeMeshes.BuildEach(HedgerowsName, tile));
            Gatherings.Of(HedgerowsName, Solidity.Hardened(hedgerows));
            var footpaths = plan.Footpaths.Select(footpath => footpath.Line).ToList();
            return new Countryside(fields, shapes.Standards, shapes.Hedges, footpaths);
        }

        private static KeptClear KeptClearOf(Pound pound)
        {
            var keptClear = new KeptClear();
            keptClear.AroundThePound(pound.Line);
            foreach (var canal in MapLines.ReadIfPresent(MapLayers.Canal)) keptClear.AroundCanal(canal);
            foreach (var river in RiversLayer.OnTheMap()) keptClear.AroundTheRiver(river);
            foreach (var railway in MapLines.ReadIfPresent(MapLayers.Railway)) keptClear.AroundTheRailway(railway);
            foreach (var road in RoadsLayer.OnTheMap()) keptClear.AroundRoad(road);
            FarmsLayer.KeepTheHedgesOff(keptClear, pound);
            foreach (var approach in BridgesLayer.Approaches(pound)) keptClear.AroundBridgeApproach(approach, BridgeApproaches.EmbankmentReachMetres);
            return keptClear;
        }
    }
}
