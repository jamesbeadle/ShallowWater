using System.Collections.Generic;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Trapped
{
    public sealed class MooredBoat
    {
        private const double NoPull = 0;

        private readonly SurgeOnTheLines surge;
        private double rangedMetres;

        public MooredBoat(BoatMotion hull, Berth berth, double waterSide, MooredLines lines)
        {
            Hull = hull;
            Owner = berth.Owner;
            IsRangeLit = berth.IsRangeLit;
            WaterSide = waterSide;
            Lines = lines;
            surge = new SurgeOnTheLines(lines.SlackMetres);
        }

        public BoatMotion Hull { get; }
        public BoatOwner Owner { get; }
        public bool IsRangeLit { get; }
        public double WaterSide { get; }
        public MooredLines Lines { get; }
        public IEnumerable<GroundPoint> Bollards => Lines.Bollards;
        public bool IsStirring => !surge.IsStill;
        public double RangedMetres => surge.Metres;
        public double RangingMetresPerSecond => surge.MetresPerSecond;

        public void Range(double seconds, BoatMotion passing)
        {
            var isPassingClose = Hull.Position.DistanceTo(passing.Position) < LineSurge.ReachMetres;
            if (!isPassingClose && surge.IsStill) return;
            var pull = isPassingClose ? LineSurge.PullAlong(Hull, passing) : NoPull;
            surge.Advance(seconds, pull);
            Hull.Shift(Hull.Heading * (surge.Metres - rangedMetres));
            rangedMetres = surge.Metres;
        }

        public void Knock(double metresPerSecond)
        {
            surge.Knock(metresPerSecond);
        }
    }
}
