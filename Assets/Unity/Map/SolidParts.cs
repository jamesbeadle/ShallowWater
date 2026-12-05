using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShallowWater.Unity.Map
{
    public static class SolidParts
    {
        private const string PartName = "solid part";
        private const int WholeMesh = 0;

        public static void Harden(GameObject piece, Mesh mesh, int mostTriangles)
        {
            var vertices = mesh.vertices;
            var portions = TrianglePortions.NoLargerThan(mesh.triangles, mostTriangles);
            foreach (var portion in portions) HardenPart(piece, MeshOf(portion, vertices));
        }

        private static void HardenPart(GameObject piece, Mesh part)
        {
            var solid = new GameObject($"{piece.name} {PartName}");
            solid.layer = piece.layer;
            Gatherings.Within(piece.transform, solid);
            var collider = solid.AddComponent<MeshCollider>();
            collider.sharedMesh = part;
        }

        private static Mesh MeshOf(TrianglePortion portion, Vector3[] vertices)
        {
            var mesh = new Mesh();
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(portion.Points.Select(point => vertices[point]).ToList());
            mesh.SetTriangles(new List<int>(portion.Triangles), WholeMesh);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
