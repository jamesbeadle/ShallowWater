using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Shapes;
using ShallowWater.Unity.Looks;
using UnityEngine;

namespace ShallowWater.Unity.Margins
{
    public static class ReedBeds
    {
        private const float TileMetres = 200f;

        public static IEnumerable<GameObject> Grown(IEnumerable<MarginTuft> tufts)
        {
            return Grown(tufts, Finishes.For);
        }

        public static IEnumerable<GameObject> Grown(IEnumerable<MarginTuft> tufts, Func<Surface, Material> finish)
        {
            var beds = tufts.GroupBy(TileOf).SelectMany(tile => tile.GroupBy(tuft => tuft.Plant));
            return beds.Select(bed => Bed(bed.Key, bed, finish(MarginSurfaces.Of(bed.Key))));
        }

        private static GameObject Bed(MarginPlant plant, IEnumerable<MarginTuft> tufts, Material finish)
        {
            var bed = new GameObject(plant.ToString());
            var filter = bed.AddComponent<MeshFilter>();
            filter.sharedMesh = TuftCards.MeshOf(tufts);
            var renderer = bed.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = finish;
            return bed;
        }

        private static Vector2Int TileOf(MarginTuft tuft)
        {
            var foot = tuft.Foot;
            return new Vector2Int(Mathf.FloorToInt((float)foot.East / TileMetres), Mathf.FloorToInt((float)foot.North / TileMetres));
        }
    }
}
