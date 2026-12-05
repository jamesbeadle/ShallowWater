using System.Collections.Generic;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Shapes;
using ShallowWater.Unity.Looks;
using UnityEngine;

namespace ShallowWater.Unity.Trapped
{
    public readonly struct Livery
    {
        private static readonly Surface[] Paintwork = { Surface.PlainCabin, Surface.BackDoors, Surface.Cratch, Surface.Can };

        private readonly Color frame;
        private readonly Color panel;
        private readonly float sootShare;

        public Livery(Color frame, Color panel, float sootShare)
        {
            this.frame = frame;
            this.panel = panel;
            this.sootShare = sootShare;
        }

        public void Paint(IReadOnlyDictionary<Surface, MeshRenderer> parts, BoatForm form)
        {
            foreach (var surface in Paintwork)
            {
                var isFitted = parts.TryGetValue(surface, out var part);
                if (!isFitted) continue;
                var paint = Mixed(part.sharedMaterial);
                var areTheShutDoors = surface == Surface.BackDoors && form.IsShutUp;
                if (areTheShutDoors) ShutDoorsLook.Hang(paint);
                part.SetPropertyBlock(paint);
            }
        }

        private MaterialPropertyBlock Mixed(Material finish)
        {
            var paint = new MaterialPropertyBlock();
            PaintworkColours.Repaint(paint, frame, panel);
            paint.SetFloat(LookProperties.Soot, finish.GetFloat(LookProperties.Soot) * sootShare);
            return paint;
        }
    }
}
