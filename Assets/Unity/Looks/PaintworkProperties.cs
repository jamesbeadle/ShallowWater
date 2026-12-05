using UnityEngine;

namespace ShallowWater.Unity.Looks
{
    public static class PaintworkProperties
    {
        public static readonly int FirstPanel = Shader.PropertyToID("_FirstPanel");
        public static readonly int SecondPanel = Shader.PropertyToID("_SecondPanel");
        public static readonly int PanelHeights = Shader.PropertyToID("_PanelHeights");
        public static readonly int Decoration = Shader.PropertyToID("_Decoration");
        public static readonly int Fade = Shader.PropertyToID("_Fade");
    }
}
