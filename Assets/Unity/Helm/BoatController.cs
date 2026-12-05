using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;
using UnityEngine;

namespace ShallowWater.Unity.Helm
{
    public sealed class BoatController : MonoBehaviour
    {
        private const float LongestStepSeconds = 1f / 30;
        private const double Amidships = 0;

        private readonly Throttle throttle = new Throttle();
        private Pound pound;
        private Mooring mooring = new Mooring();

        public BoatMotion Motion { get; private set; }
        public TrappedFleet Fleet { get; private set; } = TrappedFleet.None;
        public bool IsManned { get; private set; } = true;
        public ThrottleNotch Notch => throttle.Notch;
        public float RudderShare => Motion == null ? 0 : (float)Motion.Rudder;
        public float ThrustShare => Motion == null ? 0 : (float)Motion.ThrustShare;
        public EngineState EngineState => Motion == null ? default : Motion.EngineState;
        public float SpeedShare => Motion == null ? 0 : (float)(Motion.SpeedMetresPerSecond / BoatHandling.TopSpeedMetresPerSecond);
        public float SwingRadiansPerSecond => Motion == null ? 0 : (float)Motion.SwingRadiansPerSecond;

        public void Launch(BoatMotion motion, Pound water)
        {
            Motion = motion;
            pound = water;
            Place();
        }

        public void TakeTheHelm()
        {
            IsManned = true;
        }

        public void LeaveTheHelm()
        {
            throttle.Stop();
            IsManned = false;
        }

        public void Moored(Mooring lines)
        {
            mooring = lines;
        }

        public void Among(TrappedFleet trapped)
        {
            Fleet = trapped;
        }

        private void Update()
        {
            if (Motion == null) return;
            if (IsManned) WorkTheLever();
            var rudder = IsManned ? HelmInput.Rudder() : Amidships;
            var steps = Mathf.CeilToInt(Time.deltaTime / LongestStepSeconds);
            for (var step = 0; step < steps; step++) Advance(Time.deltaTime / steps, rudder);
            Place();
        }

        private void Advance(float seconds, double rudder)
        {
            if (mooring.IsFast)
            {
                Motion.LieAgainstTheLine(seconds, throttle.Notch);
                return;
            }
            Steer(seconds, rudder);
        }

        private void Steer(float seconds, double rudder)
        {
            var suction = BankSuction.On(Motion, pound);
            var pull = MooringPull.On(mooring, Motion);
            Motion.Advance(seconds, throttle.Notch, rudder, suction + pull);
            Banks.Keep(Motion, pound);
            HullContact.Keep(Motion, Fleet.Boats);
        }

        private void WorkTheLever()
        {
            if (HelmInput.IsOpeningUp()) throttle.Forward();
            if (HelmInput.IsEasingOff()) throttle.Back();
            if (HelmInput.IsStopping()) throttle.Stop();
        }

        private void Place()
        {
            var position = Motion.Position;
            transform.position = new Vector3((float)position.East, (float)Heights.WaterMetres, (float)position.North);
            transform.rotation = Quaternion.Euler(0, (float)Motion.Bearing * Mathf.Rad2Deg, 0);
        }
    }
}
