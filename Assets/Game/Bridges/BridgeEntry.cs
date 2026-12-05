using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Bridges
{
    public readonly struct BridgeEntry
    {
        public const int NoRoad = -1;
        private const int NoNumber = 0;
        private const string NumberedAs = " No ";

        public BridgeEntry(string name, int number, GroundPoint place, int roadIndex, bool isLimewashed)
        {
            Name = name;
            Number = number;
            Place = place;
            RoadIndex = roadIndex;
            IsLimewashed = isLimewashed;
        }

        public string Name { get; }
        public int Number { get; }
        public GroundPoint Place { get; }
        public int RoadIndex { get; }
        public bool IsLimewashed { get; }
        public bool CarriesARoad => RoadIndex != NoRoad;
        public bool IsNumbered => Number != NoNumber;
        public string Title => IsNumbered ? Name + NumberedAs + Number : Name;
    }
}
