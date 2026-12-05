using System;

namespace ShallowWater.Game.Guns
{
    public sealed class Hold
    {
        private const double Steady = 1;
        private const double BreathRadians = 0.0035;
        private const double SwayRadians = 0.0016;
        private const double TremorRadians = 0.0005;
        private const double UnsteadyWhenJustRaised = 3;
        private const double SettlesInSeconds = 0.9;
        private const double UnsteadyWhenStraining = 2.5;
        private const double JoltedBackToSeconds = 0.5;
        private const double SwayUpPerSecond = 3.8;
        private const double SwayAcrossPerSecond = 2.9;
        private const double TremorUpPerSecond = 16.3;
        private const double TremorAcrossPerSecond = 13.1;
        private const double OutOfStepRadians = 1.3;

        private readonly Breath breath = new Breath();
        private double raisedSeconds;
        private double clockSeconds;

        public bool IsBreathHeld => breath.IsHeld;
        public double Unsteadiness => Steady + UnsteadyWhenJustRaised * Math.Exp(-raisedSeconds / SettlesInSeconds) + UnsteadyWhenStraining * breath.StrainShare;

        public Wander Wander
        {
            get
            {
                var up = SwayRadians * Math.Sin(clockSeconds * SwayUpPerSecond) + TremorRadians * Math.Sin(clockSeconds * TremorUpPerSecond);
                var across = SwayRadians * Math.Sin(clockSeconds * SwayAcrossPerSecond + OutOfStepRadians) + TremorRadians * Math.Sin(clockSeconds * TremorAcrossPerSecond);
                var unsteadiness = Unsteadiness;
                return new Wander(up * unsteadiness + BreathRadians * breath.RiseShare, across * unsteadiness);
            }
        }

        public void Raise()
        {
            raisedSeconds = 0;
        }

        public void Jolt()
        {
            raisedSeconds = Math.Min(raisedSeconds, JoltedBackToSeconds);
        }

        public void Work(double seconds, bool isBreathWantedHeld)
        {
            raisedSeconds += seconds;
            clockSeconds += seconds;
            breath.Work(seconds, isBreathWantedHeld);
        }
    }
}
