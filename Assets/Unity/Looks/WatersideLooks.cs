using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;
using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class WatersideLooks
    {
        private static readonly Dictionary<Surface, Func<Material>> BySurface = new Dictionary<Surface, Func<Material>>
        {
            { Surface.Reeds, ReedLook.Reeds },
            { Surface.Reedmace, ReedLook.Reedmace },
            { Surface.Sedge, ReedLook.Sedge },
            { Surface.Rush, ReedLook.Rush },
            { Surface.AlderBark, BarkLook.Alder },
            { Surface.AlderLeaves, FoliageLook.Alder },
            { Surface.WillowBark, BarkLook.Willow },
            { Surface.WillowLeaves, FoliageLook.Willow },
            { Surface.CulvertShadow, () => WeatheredLook.Of(RiverPalette.CulvertShadow, Weathering.Mud) },
        };

        public static Material Made(Surface surface)
        {
            var isKnown = BySurface.TryGetValue(surface, out var look);
            if (isKnown) return look();
            throw new ArgumentException($"No look is known for the {surface} surface.", nameof(surface));
        }
    }
}
