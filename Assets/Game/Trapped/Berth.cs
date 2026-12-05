using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public readonly struct Berth
    {
        public const double HeadedSouth = 1;
        public const double HeadedNorth = -1;

        public Berth(Landmark landmark, double metresSouth, double heading, BoatOwner owner, Stove stove)
        {
            Landmark = landmark;
            MetresSouth = metresSouth;
            Heading = heading;
            Owner = owner;
            IsRangeLit = stove == Stove.Lit;
        }

        public Landmark Landmark { get; }
        public double MetresSouth { get; }
        public double Heading { get; }
        public BoatOwner Owner { get; }
        public bool IsRangeLit { get; }
        public bool IsHeadedSouth => Heading == HeadedSouth;
    }
}
