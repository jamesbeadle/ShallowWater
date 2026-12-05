using System;

namespace ShallowWater.Game.Walking
{
    public sealed class Wind
    {
        private const double BlownAfterSeconds = 30;
        private const double RecoveredAfterSeconds = 45;
        private const double Fresh = 0;
        private const double Blown = 1;

        public double Share { get; private set; }

        public void Draw(double seconds, double speedMetresPerSecond)
        {
            var running = WalkingPace.RunShare(speedMetresPerSecond);
            var spent = running / BlownAfterSeconds - (Blown - running) / RecoveredAfterSeconds;
            Share = Math.Clamp(Share + spent * seconds, Fresh, Blown);
        }
    }
}
