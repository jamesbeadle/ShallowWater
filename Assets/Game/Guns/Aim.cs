namespace ShallowWater.Game.Guns
{
    public sealed class Aim
    {
        private readonly Hold hold = new Hold();
        private readonly Recoil recoil = new Recoil();

        public bool IsBreathHeld => hold.IsBreathHeld;

        public Wander Wander
        {
            get
            {
                var wander = hold.Wander;
                return wander.Risen(recoil.RiseRadians);
            }
        }

        public void Raise()
        {
            hold.Raise();
        }

        public void Work(double seconds, bool isBreathWantedHeld)
        {
            hold.Work(seconds, isBreathWantedHeld);
            recoil.Work(seconds);
        }

        public void Kick(Rifle rifle)
        {
            recoil.Kick(rifle.RecoilMetresPerSecond);
            hold.Jolt();
        }
    }
}
