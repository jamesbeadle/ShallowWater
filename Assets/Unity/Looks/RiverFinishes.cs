using System.Collections.Generic;
using ShallowWater.Game.Shapes;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShallowWater.Unity.Looks
{
    public static class RiverFinishes
    {
        private const int BeforeTheGround = (int)RenderQueue.Geometry - 20;
        private const int BetweenTheChannelAndTheGround = (int)RenderQueue.Geometry - 10;

        private static readonly Dictionary<Surface, Material> Made = new Dictionary<Surface, Material>();

        public static Material For(Surface surface)
        {
            var isMade = Made.TryGetValue(surface, out var finish);
            var isStillAlive = isMade && finish != null;
            if (isStillAlive) return finish;
            finish = SurfaceLooks.Made(surface);
            finish.renderQueue = BeforeTheGround;
            Made[surface] = finish;
            return finish;
        }

        public static Material Opening()
        {
            var opening = LookShaders.Made(LookShaders.GroundOpening);
            opening.renderQueue = BetweenTheChannelAndTheGround;
            return opening;
        }
    }
}
