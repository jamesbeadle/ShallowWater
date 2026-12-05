using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShallowWater.Unity.Map
{
    public static class Solidity
    {
        private const int MostTrianglesInACollider = 1000000;
        private const int WholeMesh = 0;
        private const int CornersInATriangle = 3;

        public static List<GameObject> Hardened(IEnumerable<GameObject> built)
        {
            var hardened = built.ToList();
            foreach (var piece in hardened) Harden(piece);
            return hardened;
        }

        public static GameObject Harden(GameObject piece)
        {
            var filter = piece.GetComponent<MeshFilter>();
            var mesh = filter.sharedMesh;
            var isEmpty = mesh.vertexCount == 0;
            if (isEmpty) return piece;
            var triangleCount = mesh.GetIndexCount(WholeMesh) / CornersInATriangle;
            var isTooLargeForOneCollider = triangleCount > MostTrianglesInACollider;
            if (isTooLargeForOneCollider) return HardenedInParts(piece, mesh);
            var collider = piece.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            return piece;
        }

        private static GameObject HardenedInParts(GameObject piece, Mesh mesh)
        {
            SolidParts.Harden(piece, mesh, MostTrianglesInACollider);
            return piece;
        }
    }
}
