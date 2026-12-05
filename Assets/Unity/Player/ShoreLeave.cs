using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Walking;
using ShallowWater.Unity.Helm;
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
        private Moorer moorer;
        private BoatStep step;
        private HelmStand helm;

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
            var deck = GetComponentInChildren<Riding>().transform;
            figure = FigureModel.Askew();
            var askew = figure.Root;
            walking = askew.gameObject.AddComponent<WalkerController>();
            walking.Ready(ground, figure, camera);
            moorer = gameObject.AddComponent<Moorer>();
            var trapped = boat.Fleet;
            moorer.Ready(figure, walking, new MooringPosts(trapped.BollardsLeftFree(water), ground), new SurfaceBeneath(water, boat.Motion));
            step = gameObject.AddComponent<BoatStep>();
            step.Ready(figure, deck);
            helm = new HelmStand(figure, deck, boat);
            walking.enabled = false;
            helm.Take();
            view.Follow(transform, CameraFraming.AtTheHelm);
        }

        private void Update()
        {
            if (boat == null || step.IsCrossing) return;
            var motion = boat.Motion;
            if (!IsAshore) helm.Hold();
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
            view.Follow(askew, CameraFraming.Ashore);
            CanStepAshore = false;
            moorer.enabled = false;
            step.Ashore(askew.position, Landed);
        }

        private void Landed()
        {
            walking.SetOff(walking.Position, step.FacingRadians);
            walking.enabled = true;
            moorer.enabled = true;
            moorer.TakeTheLineAshore();
            IsAshore = true;
        }

        private void StepAboard()
        {
            moorer.TakeTheLineAboard();
            walking.enabled = false;
            view.Follow(transform, CameraFraming.AtTheHelm);
            IsAshore = false;
            CanStepAboard = false;
            step.Aboard(helm.Take);
        }
    }
}
