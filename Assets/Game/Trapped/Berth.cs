using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public readonly struct Berth
    {
        public const double HeadedSouth = 1;
        public const double HeadedNorth = -1;

        private const bool HasAButty = true;
        private const bool LiesAlone = false;

        public Berth(Landmark landmark, double metresSouth, double heading, Craft craft)
            : this(new BerthPlace(landmark, metresSouth, heading), craft, default, LiesAlone)
        {
        }

        private Berth(BerthPlace place, Craft craft, Craft butty, bool hasAButtyAbreast)
        {
            Place = place;
            Craft = craft;
            Butty = butty;
            HasAButtyAbreast = hasAButtyAbreast;
        }

        public BerthPlace Place { get; }
        public Craft Craft { get; }
        public Craft Butty { get; }
        public bool HasAButtyAbreast { get; }
        public double Heading => Place.Heading;

        public Berth WithAbreast(Craft butty)
        {
            return new Berth(Place, Craft, butty, HasAButty);
        }
    }
}
