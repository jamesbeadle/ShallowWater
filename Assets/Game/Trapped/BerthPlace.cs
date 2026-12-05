using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public readonly struct BerthPlace
    {
        public BerthPlace(Landmark landmark, double metresSouth, double heading)
        {
            Landmark = landmark;
            MetresSouth = metresSouth;
            Heading = heading;
        }

        public Landmark Landmark { get; }
        public double MetresSouth { get; }
        public double Heading { get; }
    }
}
