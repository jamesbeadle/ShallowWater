using System.Collections.Generic;
using ShallowWater.Game.Woods;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Woods
{
    public static class LeafCards
    {
        private const int Seed = 1938;
        private const float FullTurnRadians = 2 * Mathf.PI;
        private static readonly Vector2[] AboutTheCentre = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };

        public static Mesh MeshOf(IReadOnlyList<LeafClump> leaves)
        {
            var random = new System.Random(Seed);
            var laid = new CardMesh(AboutTheCentre);
            foreach (var clump in leaves) Add(laid, clump, (float)random.NextDouble() * FullTurnRadians);
            return laid.Built();
        }

        private static void Add(CardMesh laid, LeafClump clump, float spin)
        {
            var card = new Vector4((float)clump.SizeMetres, (float)clump.Seed, (float)clump.Depth, spin);
            laid.Add(WorldVectors.Of(clump.Centre), WorldVectors.Of(clump.Outward), card);
        }
    }
}
