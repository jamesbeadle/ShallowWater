using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Railways;
using ShallowWater.Game.Roads;
using ShallowWater.Unity.Looks;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShallowWater.Unity.Map
{
    public static class RailwayLayer
    {
        private const string LayerName = "Railway";
        private const string CuttingsName = "Railway cuttings";
        private const string OpeningName = "Railway opening in the ground";

        public static List<Railway> OnTheMap()
        {
            if (!MapFiles.Has(MapLayers.Railway)) return new List<Railway>();
            return DrawableRecords().Select(RailwayOf).ToList();
        }

        public static void Lay(GroundLine pound, IEnumerable<Road> roads)
        {
            if (!OptionalLayer.IsPresent(MapLayers.Railway)) return;
            var records = DrawableRecords();
            var railways = records.Select(RailwayOf).ToList();
            var canals = MapLines.ReadIfPresent(MapLayers.Canal).Append(pound);
            var crossers = Crossers.OfRoads(roads).Concat(Crossers.OfCanals(canals)).Concat(Crossers.OfRivers(RiversLayer.OnTheMap())).Concat(Crossers.OfRailways(railways)).ToList();
            var built = records.Zip(railways, (record, railway) => RailwayWorks.Of(railway, crossers, ViaductsOn(railway, record))).SelectMany(Built);
            Gatherings.Of(LayerName, built.ToList());
        }

        private static List<LineRecord> DrawableRecords()
        {
            return MapLines.Records(MapLayers.Railway).Where(record => record.ToLine().IsDrawable).ToList();
        }

        private static Railway RailwayOf(LineRecord record)
        {
            var levels = record.levels ?? Array.Empty<float>();
            return new Railway(record.ToLine(), levels.Select(level => (double)level));
        }

        private static IEnumerable<Span> ViaductsOn(Railway railway, LineRecord record)
        {
            var viaducts = record.viaducts ?? Array.Empty<ViaductRecord>();
            return viaducts.Select(viaduct => FlatPoints.Read(viaduct.ends)).Select(ends => railway.Between(ends.First(), ends.Last()));
        }

        private static IEnumerable<GameObject> Built(RailwayWorks works)
        {
            var shapes = RailwayShapes.Of(works);
            var inTheCuttings = shapes.Sunk;
            var sunk = inTheCuttings.BySurface.Select(surface => ShapeMeshes.Build($"{CuttingsName} {surface.Key}", surface.Value, RiverFinishes.For(surface.Key)));
            var solid = Solidity.Hardened(ShapeMeshes.BuildEach(LayerName, shapes.Raised).Concat(sunk));
            return solid.Append(OpeningOver(shapes));
        }

        private static GameObject OpeningOver(RailwayShapes shapes)
        {
            var opening = ShapeMeshes.Build(OpeningName, shapes.OpeningInTheGround, RiverFinishes.Opening());
            var renderer = opening.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return opening;
        }
    }
}
