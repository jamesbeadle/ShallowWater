using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Wildlife
{
    public sealed class Roaming
    {
        private const double Arrived = 1;
        private const double Setting = 0;
        private const double HalfATurn = Math.PI;
        private const double Unhurried = 1;
        private const double FleesFaster = 1.6;
        private const double RestlessShare = 0.6;

        private readonly IReadOnlyList<WorldPoint> stations;
        private readonly Habit habit;
        private int at;
        private int towards;
        private double share = Setting;
        private double pauseSeconds;
        private double haste = Unhurried;

        public Roaming(IReadOnlyList<WorldPoint> stations, Habit habit, Random random)
        {
            this.stations = stations;
            this.habit = habit;
            at = random.Next(stations.Count);
            towards = at;
            pauseSeconds = PauseFrom(random);
        }

        public bool IsMoving => pauseSeconds <= Setting && towards != at;
        public double Bearing => Heading.Bearing;

        public WorldPoint Position
        {
            get
            {
                var from = stations[at];
                var hop = habit.HopHeightMetres * Math.Sin(HalfATurn * share);
                return (Offset.Between(from, stations[towards]) * share + Offset.Up * hop).From(from);
            }
        }

        private GroundPoint Heading => stations[towards].Place - stations[at].Place;

        public void Work(double seconds, Random random)
        {
            var isResting = pauseSeconds > Setting;
            if (isResting)
            {
                Rest(seconds, random);
                return;
            }
            var flight = Offset.Between(stations[at], stations[towards]).Length;
            share = Math.Min(Arrived, share + seconds * habit.SpeedMetresPerSecond * haste / flight);
            if (share >= Arrived) Arrive(random);
        }

        public void Flee(WorldPoint danger, Random random)
        {
            if (IsMoving) return;
            pauseSeconds = Setting;
            haste = FleesFaster;
            towards = Refuges.FartherOfTwo(stations, at, danger, random);
        }

        public void Fidget(double wariness)
        {
            pauseSeconds *= Unhurried - RestlessShare * wariness;
        }

        private void Rest(double seconds, Random random)
        {
            pauseSeconds -= seconds;
            var isSettingOff = pauseSeconds <= Setting;
            if (isSettingOff) towards = Refuges.Another(stations, at, random);
        }

        private void Arrive(Random random)
        {
            at = towards;
            share = Setting;
            haste = Unhurried;
            pauseSeconds = PauseFrom(random);
        }

        private double PauseFrom(Random random)
        {
            return habit.ShortestPauseSeconds + random.NextDouble() * (habit.LongestPauseSeconds - habit.ShortestPauseSeconds);
        }
    }
}
