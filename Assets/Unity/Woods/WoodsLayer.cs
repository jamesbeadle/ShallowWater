using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Woods;
using ShallowWater.Unity.Looks;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Woods
{
    public static class WoodsLayer
    {
        private const string WoodsName = "Woods";
        private const string FloorName = "Woodland floor";

        public static IReadOnlyList<Tree> Plant(IEnumerable<Tree> standards)
        {
            var woods = MapAreas.ReadIfPresent(MapLayers.Woods);
            var floor = new Shape();
            foreach (var wood in woods) floor.Append(WoodFloor.Under(wood));
            Solidity.Harden(ShapeMeshes.Build(FloorName, floor, Finishes.For(Surface.WoodlandFloor)));
            var channels = RiversLayer.Channels();
            var onDryGround = woods.SelectMany(WoodPlanting.Within).Where(tree => !channels.IsCovering(tree.Position));
            var trees = onDryGround.Concat(standards).ToList();
            var renderer = new GameObject(WoodsName).AddComponent<WoodsRenderer>();
            renderer.Plant(trees);
            return trees;
        }
    }
}
