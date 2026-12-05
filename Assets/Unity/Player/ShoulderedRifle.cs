using ShallowWater.Game.Guns;
using ShallowWater.Game.People;
using ShallowWater.Unity.World;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class ShoulderedRifle
    {
        private const float Level = 0;

        private readonly FigureModel figure;
        private readonly WalkerController walking;
        private readonly OrbitCamera view;
        private readonly CarriedRifles carried;

        public ShoulderedRifle(FigureModel model, WalkerController walker, OrbitCamera camera, Rifles rifles)
        {
            figure = model;
            walking = walker;
            view = camera;
            carried = new CarriedRifles(model, rifles);
        }

        public Transform Sights => view.transform;

        public void Show(bool isCarried)
        {
            carried.Show(isCarried);
        }

        public void Raise()
        {
            walking.enabled = false;
            carried.Shoulder();
            var rifle = carried.InHand;
            view.Follow(carried.Eye, CameraFraming.Sighting(rifle.Sight));
        }

        public void Lower(bool isAshore)
        {
            carried.Carry();
            if (!isAshore) return;
            walking.enabled = true;
            view.Follow(figure.Root, CameraFraming.Ashore);
        }

        public void Change()
        {
            carried.Carry();
        }

        public void Aim(Wander wander)
        {
            var laid = LaidDegrees(wander);
            walking.SetOff(walking.Position, laid.y * Mathf.Deg2Rad);
            var muzzleDownDegrees = laid.x;
            figure.Pose(AimingPose.At(carried.InHand, muzzleDownDegrees * Mathf.Deg2Rad));
            carried.Point(muzzleDownDegrees);
        }

        public void Sight(Wander wander)
        {
            var laid = LaidDegrees(wander);
            var sights = Sights;
            sights.rotation = Quaternion.Euler(laid.x, laid.y, Level);
        }

        private Vector2 LaidDegrees(Wander wander)
        {
            var upDegrees = (float)wander.UpRadians * Mathf.Rad2Deg;
            var acrossDegrees = (float)wander.AcrossRadians * Mathf.Rad2Deg;
            return new Vector2(view.PitchDegrees - upDegrees, view.YawDegrees + acrossDegrees);
        }
    }
}
