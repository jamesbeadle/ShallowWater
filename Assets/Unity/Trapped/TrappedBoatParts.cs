using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Looks;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Trapped
{
    public sealed class TrappedBoatParts
    {
        private const string SternGearName = "Rudder and tiller";
        private const float OnTheCentreline = 0;
        private const float AtTheWaterline = 0;

        private readonly Dictionary<BoatForm, Dictionary<Surface, Mesh>> hulls = new Dictionary<BoatForm, Dictionary<Surface, Mesh>>();
        private readonly Dictionary<BoatForm, Dictionary<Surface, Mesh>> sternGears = new Dictionary<BoatForm, Dictionary<Surface, Mesh>>();

        public IReadOnlyDictionary<Surface, MeshRenderer> FittedTo(Transform model, BoatForm form)
        {
            var stock = new GameObject(SternGearName).transform;
            stock.SetParent(model, false);
            stock.localPosition = new Vector3(OnTheCentreline, AtTheWaterline, (float)SternGear.StockAlong);
            Fit(Built(sternGears, form, BoatShapes.SternGearOf), stock);
            return Fit(Built(hulls, form, TrappedBoatShapes.MooredAtTheOrigin), model);
        }

        private static Dictionary<Surface, Mesh> Built(Dictionary<BoatForm, Dictionary<Surface, Mesh>> built, BoatForm form, Func<BoatForm, SurfaceShapes> shapesOf)
        {
            var isBuilt = built.TryGetValue(form, out var meshes);
            if (isBuilt) return meshes;
            var surfaces = shapesOf(form);
            meshes = surfaces.BySurface.ToDictionary(surface => surface.Key, surface => ShapeMeshes.MeshOf(surface.Value));
            built[form] = meshes;
            return meshes;
        }

        private static Dictionary<Surface, MeshRenderer> Fit(Dictionary<Surface, Mesh> meshes, Transform parent)
        {
            return meshes.ToDictionary(part => part.Key, part => Fitted(part.Key, part.Value, parent));
        }

        private static MeshRenderer Fitted(Surface surface, Mesh mesh, Transform parent)
        {
            var part = new GameObject(surface.ToString());
            part.transform.SetParent(parent, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Finishes.For(surface);
            return renderer;
        }
    }
}
