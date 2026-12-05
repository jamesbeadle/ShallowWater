using System;
using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;
using ShallowWater.Unity.Map;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class BoatStep : MonoBehaviour
    {
        private const float Arrived = 1f;
        private const float Leaving = 0f;

        private FigureModel figure;
        private Transform deck;
        private Vector3 bank;
        private double leavingBearing;
        private bool isBoarding;
        private Action landed;
        private float seconds;
        private float elapsed;

        public bool IsCrossing { get; private set; }
        public double FacingRadians => YawRadiansOf(figure.Root);
        private Vector3 Helm => deck.TransformPoint(WorldVectors.Of(HelmStance.Feet));

        public void Ready(FigureModel model, Transform boatDeck)
        {
            figure = model;
            deck = boatDeck;
        }

        public void Ashore(Vector3 landing, Action onLanding)
        {
            Cross(landing, YawRadiansOf(transform), false, onLanding);
        }

        public void Aboard(Action onBoarding)
        {
            var askew = figure.Root;
            Cross(askew.position, YawRadiansOf(askew), true, onBoarding);
        }

        private void Update()
        {
            if (!IsCrossing) return;
            elapsed += Time.deltaTime;
            var share = Mathf.Clamp01(elapsed / seconds);
            Show(share);
            if (share < Arrived) return;
            IsCrossing = false;
            landed();
        }

        private void Cross(Vector3 bankPlace, double bearing, bool isSteppingAboard, Action onArriving)
        {
            bank = bankPlace;
            leavingBearing = bearing;
            isBoarding = isSteppingAboard;
            landed = onArriving;
            seconds = (float)SteppingAcross.SecondsOver(Vector3.Distance(bank, Helm));
            elapsed = Leaving;
            IsCrossing = true;
            Show(Leaving);
        }

        private void Show(float share)
        {
            var step = Step();
            var facing = Quaternion.Euler(0, (float)step.BearingAt(share) * Mathf.Rad2Deg, 0);
            var askew = figure.Root;
            askew.SetPositionAndRotation(WorldVectors.Of(step.PlaceAt(share)), facing);
            figure.Pose(step.PoseAt(share, Time.time));
        }

        private SteppingAcross Step()
        {
            var onTheBank = WorldVectors.PointOf(bank);
            var atTheHelm = WorldVectors.PointOf(Helm);
            var boatBearing = YawRadiansOf(transform);
            if (isBoarding) return SteppingAcross.Aboard(onTheBank, atTheHelm, leavingBearing, boatBearing);
            return SteppingAcross.Ashore(atTheHelm, onTheBank, leavingBearing);
        }

        private static double YawRadiansOf(Transform placed)
        {
            var angles = placed.eulerAngles;
            return angles.y * Mathf.Deg2Rad;
        }
    }
}
