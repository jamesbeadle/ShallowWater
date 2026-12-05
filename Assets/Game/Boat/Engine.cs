using System;

namespace ShallowWater.Game.Boat
{
    public sealed class Engine
    {
        private const double StoppedShare = 0.02;
        private const int Ahead = 1;
        private const double NoTime = 0;

        private int direction = Ahead;
        private double stoppedFor;

        public double Turns { get; private set; }
        public bool IsStopped => stoppedFor > NoTime;
        public EngineState State => new EngineState(Turns, IsStopped);

        public void Run(double seconds, ThrottleNotch notch)
        {
            var wanted = BoatHandling.TurnsAt[notch];
            var isTheOtherWay = wanted * direction < 0;
            if (isTheOtherWay)
            {
                Reverse(seconds, wanted);
                return;
            }
            stoppedFor = NoTime;
            Turns = Eased(Turns, wanted, seconds);
        }

        private void Reverse(double seconds, double wanted)
        {
            Turns = Eased(Turns, 0, seconds);
            var hasStopped = Math.Abs(Turns) < StoppedShare;
            stoppedFor = hasStopped ? stoppedFor + seconds : NoTime;
            if (stoppedFor < BoatHandling.ReversingPauseSeconds) return;
            direction = Math.Sign(wanted);
            stoppedFor = NoTime;
        }

        private static double Eased(double from, double to, double seconds)
        {
            var share = Math.Min(1, BoatHandling.EngineResponsePerSecond * seconds);
            return from + (to - from) * share;
        }
    }
}
