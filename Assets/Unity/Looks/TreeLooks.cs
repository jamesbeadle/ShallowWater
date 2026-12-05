using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;
using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class TreeLooks
    {
        private static readonly Dictionary<Surface, Func<Material>> BySurface = new Dictionary<Surface, Func<Material>>
        {
            { Surface.OakBark, BarkLook.Oak },
            { Surface.AshBark, BarkLook.Ash },
            { Surface.BirchBark, BarkLook.Birch },
            { Surface.PineBark, BarkLook.Pine },
            { Surface.OakLeaves, FoliageLook.Oak },
            { Surface.AshLeaves, FoliageLook.Ash },
            { Surface.BirchLeaves, FoliageLook.Birch },
            { Surface.PineNeedles, FoliageLook.Pine },
            { Surface.HazelBark, BarkLook.Hazel },
            { Surface.HazelLeaves, FoliageLook.Hazel },
        };

        public static Material Made(Surface surface)
        {
            var isKnown = BySurface.TryGetValue(surface, out var look);
            if (isKnown) return look();
            return FarmLooks.Made(surface);
        }
    }
}
