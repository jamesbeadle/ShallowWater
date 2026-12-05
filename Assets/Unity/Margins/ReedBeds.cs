using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Margins;
using ShallowWater.Unity.Looks;
using UnityEngine;

namespace ShallowWater.Unity.Margins
{
    public static class ReedBeds
    {
        private const float TileMetres = 200f;

        public static IEnumerable<GameObject> Grown(IEnumerable<MarginTuft> tufts)
        {
            var beds = tufts.GroupBy(TileOf).SelectMany(tile => tile.GroupBy(tuft => tuft.Plant));
            return beds.Select(bed => Bed(bed.Key, bed));
        }

        private static GameObject Bed(MarginPlant plant, IEnumerable<MarginTuft> tufts)
        {
            var bed = new GameObject(plant.ToString());
            var filter = bed.AddComponent<MeshFilter>();
            filter.sharedMesh = TuftCards.MeshOf(tufts);
            var renderer = bed.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Finishes.For(MarginSurfaces.Of(plant));
            return bed;
        }

        private static Vector2Int TileOf(MarginTuft tuft)
        {
            var foot = tuft.Foot;
            return new Vector2Int(Mathf.FloorToInt((float)foot.East / TileMetres), Mathf.FloorToInt((float)foot.North / TileMetres));
        }
    }
}
