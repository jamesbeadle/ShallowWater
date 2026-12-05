using UnityEngine;

namespace ShallowWater.Unity.Picture
{
    public static class MirrorSignal
    {
        private const float Shown = 1f;
        private const float Hidden = 0f;
        private static readonly int Mirror = Shader.PropertyToID("_WaterMirror");
        private static readonly int MirrorDepth = Shader.PropertyToID("_WaterMirrorDepth");
        private static readonly int MirrorSight = Shader.PropertyToID("_WaterMirrorSight");
        private static readonly int MirrorLevel = Shader.PropertyToID("_WaterMirrorLevel");
        private static readonly int MirrorShare = Shader.PropertyToID("_WaterMirrorShare");

        public static void Show(MirrorPicture picture, Matrix4x4 sight, float levelMetres)
        {
            Shader.SetGlobalTexture(Mirror, picture.Colour);
            Shader.SetGlobalTexture(MirrorDepth, picture.Depth);
            Shader.SetGlobalMatrix(MirrorSight, sight);
            Shader.SetGlobalFloat(MirrorLevel, levelMetres);
            Shader.SetGlobalFloat(MirrorShare, Shown);
        }

        public static void Hide()
        {
            Shader.SetGlobalFloat(MirrorShare, Hidden);
        }

        public static void Forget()
        {
            Shader.SetGlobalTexture(Mirror, Texture2D.blackTexture);
            Shader.SetGlobalTexture(MirrorDepth, Texture2D.blackTexture);
            Shader.SetGlobalMatrix(MirrorSight, Matrix4x4.identity);
            Hide();
        }
    }
}
