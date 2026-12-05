using System.Collections.Generic;
using ShallowWater.Game.Margins;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Margins
{
    public static class TuftCards
    {
        private const int Seed = 1938;
        private const float RoomToSwayMetres = 6f;
        private static readonly Vector2[] UpFromTheFoot = { new Vector2(-1, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(-1, 1) };

        public static Mesh MeshOf(IEnumerable<MarginTuft> tufts)
        {
            var random = new System.Random(Seed);
            var laid = new CardMesh(UpFromTheFoot);
            foreach (var tuft in tufts) Add(laid, tuft, (float)random.NextDouble());
            var mesh = laid.Built();
            var bounds = mesh.bounds;
            bounds.Expand(RoomToSwayMetres);
            mesh.bounds = bounds;
            return mesh;
        }

        private static void Add(CardMesh laid, MarginTuft tuft, float rank)
        {
            var card = new Vector4((float)tuft.HeightMetres, (float)tuft.Seed, (float)tuft.WidthMetres, rank);
            laid.Add(WorldVectors.Of(tuft.Foot), Vector3.up, card);
        }
    }
}
