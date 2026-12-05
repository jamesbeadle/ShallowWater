using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShallowWater.Unity.Map
{
    public sealed class CardMesh
    {
        private const int WholeMesh = 0;
        private const int CornerChannel = 0;
        private const int CardChannel = 1;
        private static readonly int[] TwoTriangles = { 0, 2, 1, 0, 3, 2 };

        private readonly Vector2[] cornersOfACard;
        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Vector2> corners = new List<Vector2>();
        private readonly List<Vector4> cards = new List<Vector4>();
        private readonly List<int> triangles = new List<int>();

        public CardMesh(Vector2[] cornersOfACard)
        {
            this.cornersOfACard = cornersOfACard;
        }

        public void Add(Vector3 anchor, Vector3 normal, Vector4 card)
        {
            foreach (var corner in TwoTriangles) triangles.Add(vertices.Count + corner);
            foreach (var corner in cornersOfACard)
            {
                vertices.Add(anchor);
                normals.Add(normal);
                corners.Add(corner);
                cards.Add(card);
            }
        }

        public Mesh Built()
        {
            var mesh = new Mesh();
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(CornerChannel, corners);
            mesh.SetUVs(CardChannel, cards);
            mesh.SetTriangles(triangles, WholeMesh);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
