using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Trapped
{
    public sealed class MooredBoat
    {
        private readonly Craft craft;
        private readonly BerthSurge surge;
        private double rangedMetres;

        private MooredBoat(BoatMotion hull, Craft craft, double waterSide, BerthSurge surge)
        {
            Hull = hull;
            this.craft = craft;
            WaterSide = waterSide;
            this.surge = surge;
        }

        public static MooredBoat Ashore(BoatMotion hull, Craft craft, MooredLines lines, BerthSurge surge)
        {
            return new MooredBoat(hull, craft, lines.WaterSide, surge) { Lines = lines, IsAshore = true };
        }

        public static MooredBoat Abreast(BoatMotion hull, Craft craft, MooredBoat inside)
        {
            return new MooredBoat(hull, craft, inside.WaterSide, inside.surge) { MadeFastTo = inside };
        }

        public BoatMotion Hull { get; }
        public string Name => craft.Name;
        public BoatForm Form => craft.Form;
        public BoatOwner Owner => craft.Owner;
        public bool IsRangeLit => craft.IsRangeLit;
        public double WaterSide { get; }
        public bool IsAshore { get; private set; }
        public MooredLines Lines { get; private set; }
        public MooredBoat MadeFastTo { get; private set; }
        public IEnumerable<GroundPoint> Bollards => IsAshore ? Lines.Bollards : Enumerable.Empty<GroundPoint>();
        public bool IsStirring => !surge.IsStill;
        public double RangedMetres => surge.Metres;
        public double RangingMetresPerSecond => surge.MetresPerSecond;

        public void Range(double seconds, BoatMotion passing)
        {
            if (IsAshore) surge.Range(seconds, passing);
            Hull.Shift(Hull.Heading * (surge.Metres - rangedMetres));
            rangedMetres = surge.Metres;
        }

        public void Knock(double metresPerSecond)
        {
            surge.Knock(metresPerSecond);
        }
    }
}
