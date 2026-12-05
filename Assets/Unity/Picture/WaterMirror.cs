using System;
using ShallowWater.Game.Ground;
using UnityEngine;

namespace ShallowWater.Unity.Picture
{
    [DefaultExecutionOrder(AfterEveryFigureIsPosed)]
    public sealed class WaterMirror : MonoBehaviour
    {
        private const int AfterEveryFigureIsPosed = 2000;
        private const string LowestTierWithAMirror = "High";
        private const int NoSuchTier = -1;
        private const float LevelMetres = (float)Heights.WaterMetres;
        private Camera helm;
        private MirrorCamera mirror;
        private MirrorPicture picture;
        private int lowestTier;
        private bool isDrawn;

        private bool IsTierHighEnough => lowestTier != NoSuchTier && QualitySettings.GetQualityLevel() >= lowestTier;

        private bool IsEyeAboveTheWater
        {
            get
            {
                var eye = transform.position;
                return eye.y > LevelMetres;
            }
        }

        private void Awake()
        {
            helm = GetComponent<Camera>();
            mirror = MirrorCamera.Made();
            picture = new MirrorPicture();
            lowestTier = Array.IndexOf(QualitySettings.names, LowestTierWithAMirror);
            MirrorSignal.Forget();
        }

        private void OnEnable()
        {
            Camera.onPreCull += ShowTo;
            Camera.onPostRender += HideAfter;
        }

        private void OnDisable()
        {
            Camera.onPreCull -= ShowTo;
            Camera.onPostRender -= HideAfter;
            PutAway();
        }

        private void OnDestroy()
        {
            mirror.Scrap();
        }

        private void LateUpdate()
        {
            var isWanted = IsTierHighEnough && IsEyeAboveTheWater;
            if (!isWanted) PutAway();
            if (isWanted) Draw();
        }

        private void ShowTo(Camera camera)
        {
            var isShown = isDrawn && camera == helm;
            if (isShown) MirrorSignal.Show(picture, mirror.Sight, LevelMetres);
        }

        private void HideAfter(Camera camera)
        {
            if (camera != helm) return;
            MirrorSignal.Hide();
        }

        private void Draw()
        {
            picture.SizeFor(helm);
            mirror.Face(helm, LevelMetres);
            mirror.Draw(picture);
            isDrawn = true;
        }

        private void PutAway()
        {
            if (!isDrawn) return;
            MirrorSignal.Forget();
            picture.Release();
            isDrawn = false;
        }
    }
}
