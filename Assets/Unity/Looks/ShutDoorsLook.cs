using ShallowWater.Game.Boat;
using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class ShutDoorsLook
    {
        private const float PlainPanels = 0;
        private const float Unused = 0;

        public static void Hang(MaterialPropertyBlock doors)
        {
            var stile = (float)SparrowForm.DoorStileMetres;
            var meeting = (float)SparrowForm.HatchHalfWidthMetres - stile;
            doors.SetVector(PaintworkProperties.FirstPanel, new Vector4(-meeting, -stile, Unused, Unused));
            doors.SetVector(PaintworkProperties.SecondPanel, new Vector4(stile, meeting, Unused, Unused));
            doors.SetFloat(PaintworkProperties.Decoration, PlainPanels);
        }
    }
}
