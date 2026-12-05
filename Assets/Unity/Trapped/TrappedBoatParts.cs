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

        private readonly Dictionary<Surface, Mesh> hull;
        private readonly Dictionary<Surface, Mesh> sternGear;

        private TrappedBoatParts(Dictionary<Surface, Mesh> hull, Dictionary<Surface, Mesh> sternGear)
        {
            this.hull = hull;
            this.sternGear = sternGear;
        }

        public static TrappedBoatParts Made()
        {
            return new TrappedBoatParts(MeshesOf(TrappedBoatShapes.MooredAtTheOrigin()), MeshesOf(SternGear.AboutTheStock()));
        }

        public IReadOnlyDictionary<Surface, MeshRenderer> FittedTo(Transform model)
        {
            var stock = new GameObject(SternGearName).transform;
            stock.SetParent(model, false);
            stock.localPosition = new Vector3(OnTheCentreline, AtTheWaterline, (float)SternGear.StockAlong);
            Fit(sternGear, stock);
            return Fit(hull, model);
        }

        private static Dictionary<Surface, Mesh> MeshesOf(SurfaceShapes surfaces)
        {
            return surfaces.BySurface.ToDictionary(surface => surface.Key, surface => ShapeMeshes.MeshOf(surface.Value));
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
