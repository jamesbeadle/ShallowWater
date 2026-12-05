using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.People;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Walking;
using ShallowWater.Unity.Helm;
using ShallowWater.Unity.Map;
using ShallowWater.Unity.World;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class ShoreLeave : MonoBehaviour
    {
        private BoatController boat;
        private Pound pound;
        private FigureModel figure;
        private WalkerController walking;
        private OrbitCamera view;
        private Transform deck;
        private Moorer moorer;

        public FigureModel Figure => figure;
        public Transform Askew => figure.Root;
        public WalkerController Walking => walking;
        public bool IsAshore { get; private set; }
        public bool CanStepAshore { get; private set; }
        public bool CanStepAboard { get; private set; }
        public bool IsHeldAshoreByTheLine { get; private set; }

        public void Crew(Pound water, Land ground, OrbitCamera camera)
        {
            pound = water;
            view = camera;
            boat = GetComponent<BoatController>();
            deck = GetComponentInChildren<Riding>().transform;
            figure = FigureModel.Askew();
            var askew = figure.Root;
            walking = askew.gameObject.AddComponent<WalkerController>();
            walking.Ready(ground, figure, camera);
            moorer = gameObject.AddComponent<Moorer>();
            var trapped = boat.Fleet;
            moorer.Ready(figure, walking, new MooringPosts(trapped.BollardsLeftFree(water), ground), new SurfaceBeneath(water, boat.Motion));
            StepAboard();
        }

        private void Update()
        {
            if (boat == null) return;
            var motion = boat.Motion;
            if (!IsAshore) HoldTheTiller();
            CanStepAshore = !IsAshore && Landing.CanStepAshore(motion, pound);
            var isBesideTheHelm = IsAshore && Landing.CanStepAboard(motion, walking.Position);
            var isHoldingTheLine = moorer.IsHoldingTheLine && !moorer.IsWorking;
            CanStepAboard = isBesideTheHelm && isHoldingTheLine;
            IsHeldAshoreByTheLine = isBesideTheHelm && moorer.IsLineOnThePost;
            if (!ShoreInput.IsSteppingAcross()) return;
            if (CanStepAshore) StepAshore();
            if (CanStepAboard) StepAboard();
        }

        private void StepAshore()
        {
            var motion = boat.Motion;
            boat.LeaveTheHelm();
            var askew = figure.Root;
            askew.SetParent(null, true);
            walking.SetOff(Landing.AshoreFrom(motion, pound), motion.Bearing);
            walking.enabled = true;
            moorer.TakeTheLineAshore();
            view.Follow(askew, CameraFraming.Ashore);
            IsAshore = true;
            CanStepAboard = false;
        }

        private void StepAboard()
        {
            moorer.TakeTheLineAboard();
            walking.enabled = false;
            var askew = figure.Root;
            askew.SetParent(deck, false);
            askew.localPosition = WorldVectors.Of(HelmStance.Feet);
            askew.localRotation = Quaternion.identity;
            boat.TakeTheHelm();
            HoldTheTiller();
            view.Follow(transform, CameraFraming.AtTheHelm);
            IsAshore = false;
        }

        private void HoldTheTiller()
        {
            var holding = TillerHold.At(boat.RudderShare, Time.time);
            figure.Pose(holding);
        }
    }
}
