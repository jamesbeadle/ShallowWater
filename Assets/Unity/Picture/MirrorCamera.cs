using UnityEngine;

namespace ShallowWater.Unity.Picture
{
    public sealed class MirrorCamera
    {
        private const string MirrorName = "Water mirror";
        private const float DrawnBelowTheLevelMetres = 0.03f;
        private const float NoShadows = 0f;
        private static readonly Color NothingThere = new Color(0f, 0f, 0f, 0f);
        private readonly Camera camera;

        private MirrorCamera(Camera camera)
        {
            this.camera = camera;
        }

        public Matrix4x4 Sight => MirrorMatrices.SightThrough(camera.projectionMatrix, SystemInfo.usesReversedZBuffer);

        public static MirrorCamera Made()
        {
            var camera = new GameObject(MirrorName).AddComponent<Camera>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = NothingThere;
            camera.cullingMask = ~PictureLayers.KeptOutOfTheMirror;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.useOcclusionCulling = false;
            camera.depthTextureMode = DepthTextureMode.None;
            return new MirrorCamera(camera);
        }

        public void Face(Camera helm, float levelMetres)
        {
            var reflection = MirrorMatrices.ReflectionAbout(levelMetres);
            var mirroredView = helm.worldToCameraMatrix * reflection;
            var level = MirrorMatrices.LevelSeenThrough(mirroredView, levelMetres - DrawnBelowTheLevelMetres);
            camera.fieldOfView = helm.fieldOfView;
            camera.aspect = helm.aspect;
            camera.nearClipPlane = helm.nearClipPlane;
            camera.farClipPlane = helm.farClipPlane;
            camera.worldToCameraMatrix = mirroredView;
            camera.projectionMatrix = helm.CalculateObliqueMatrix(level);
            StandWhere(helm.transform, reflection);
        }

        public void Draw(MirrorPicture picture)
        {
            var shadowDistance = QualitySettings.shadowDistance;
            var isHazy = RenderSettings.fog;
            picture.Receive(camera);
            QualitySettings.shadowDistance = NoShadows;
            RenderSettings.fog = false;
            GL.invertCulling = true;
            camera.Render();
            GL.invertCulling = false;
            RenderSettings.fog = isHazy;
            QualitySettings.shadowDistance = shadowDistance;
        }

        public void Scrap()
        {
            var isAlreadyGone = camera == null;
            if (isAlreadyGone) return;
            Object.Destroy(camera.gameObject);
        }

        private void StandWhere(Transform eye, Matrix4x4 reflection)
        {
            var forward = reflection.MultiplyVector(eye.forward);
            var upward = reflection.MultiplyVector(eye.up);
            var placement = camera.transform;
            placement.SetPositionAndRotation(reflection.MultiplyPoint(eye.position), Quaternion.LookRotation(forward, upward));
        }
    }
}
