using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Wildlife
{
    public sealed class Alarm
    {
        private const double Now = 0;
        private const double SoundMetresPerSecond = 343;

        private double untilItFleesSeconds;

        public bool IsRaised { get; private set; }
        public WorldPoint Danger { get; private set; }

        public void Raise(WorldPoint danger, double afterSeconds)
        {
            if (IsRaised) return;
            IsRaised = true;
            Danger = danger;
            untilItFleesSeconds = afterSeconds;
        }

        public bool IsDueAfter(double seconds)
        {
            if (!IsRaised) return false;
            untilItFleesSeconds -= seconds;
            var isDue = untilItFleesSeconds <= Now;
            if (isDue) IsRaised = false;
            return isDue;
        }

        public static double HeardAfterSeconds(WorldPoint shot, WorldPoint listener)
        {
            return Offset.Between(shot, listener).Length / SoundMetresPerSecond;
        }
    }
}
