using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Walking;
using ShallowWater.Unity.Looks;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShallowWater.Unity.Map
{
    public static class RiversLayer
    {
        private const string LayerName = "Rivers";
        private const string OpeningName = "Rivers opening in the ground";

        public static List<Watercourse> OnTheMap()
        {
            var waters = new List<Watercourse>();
            if (!MapFiles.Has(MapLayers.River)) return waters;
            foreach (var record in MapLines.Records(MapLayers.River)) AddWater(waters, record);
            return waters;
        }

        public static WaterLines Channels()
        {
            var channels = new WaterLines();
            foreach (var water in OnTheMap()) channels.Add(water.Line, water.ReachMetres);
            return channels;
        }

        public static LaidRivers Lay(Pound pound, IReadOnlyList<GroundLine> footpaths)
        {
            var system = RiverSystem.Of(OnTheMap(), BrookCoverings.Over(pound));
            var laid = new LaidRivers(system, Footbridges.Over(system, footpaths));
            if (!OptionalLayer.IsPresent(MapLayers.River)) return laid;
            var surfaces = RiverShapes.Of(system);
            foreach (var bridge in laid.Footbridges) FootbridgeShapes.AddTo(surfaces, bridge);
            var built = surfaces.BySurface.Select(surface => ShapeMeshes.Build($"{LayerName} {surface.Key}", surface.Value, RiverFinishes.For(surface.Key)));
            var channels = Gatherings.Of(LayerName, Solidity.Hardened(built));
            Gatherings.Within(channels.transform, OpeningOver(system));
            return laid;
        }

        private static GameObject OpeningOver(RiverSystem system)
        {
            var opening = ShapeMeshes.Build(OpeningName, RiverShapes.OpeningOver(system), RiverFinishes.Opening());
            var renderer = opening.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return opening;
        }

        private static void AddWater(List<Watercourse> waters, LineRecord record)
        {
            var line = record.ToLine();
            if (!line.IsDrawable) return;
            waters.Add(new Watercourse(record.kind, line, record.width));
        }
    }
}
