using UnityEngine;

namespace ShallowWater.Unity.Picture
{
    public static class MirrorMatrices
    {
        private const float Flipped = -1f;
        private const float Twice = 2f;
        private const float Half = 0.5f;

        public static Matrix4x4 ReflectionAbout(float levelMetres)
        {
            var reflection = Matrix4x4.identity;
            reflection.m11 = Flipped;
            reflection.m13 = Twice * levelMetres;
            return reflection;
        }

        public static Vector4 LevelSeenThrough(Matrix4x4 worldToCamera, float levelMetres)
        {
            var onTheLevel = worldToCamera.MultiplyPoint(Vector3.up * levelMetres);
            var upward = worldToCamera.MultiplyVector(Vector3.up);
            var facing = upward.normalized;
            return new Vector4(facing.x, facing.y, facing.z, -Vector3.Dot(onTheLevel, facing));
        }

        public static Matrix4x4 SightThrough(Matrix4x4 projection, bool isNearestDepthStoredAsOne)
        {
            return projection.inverse * FromPictureToClip(isNearestDepthStoredAsOne);
        }

        private static Matrix4x4 FromPictureToClip(bool isNearestDepthStoredAsOne)
        {
            var depthScale = isNearestDepthStoredAsOne ? -Twice : Twice;
            var toClip = Matrix4x4.identity;
            toClip.m00 = Twice;
            toClip.m03 = Flipped;
            toClip.m11 = Twice;
            toClip.m13 = Flipped;
            toClip.m22 = depthScale;
            toClip.m23 = -depthScale * Half;
            return toClip;
        }
    }
}
