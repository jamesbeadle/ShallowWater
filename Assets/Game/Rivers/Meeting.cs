using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public sealed class Meeting
    {
        public Meeting(Watercourse joined, bool isAtTheMouth, GroundPoint place)
        {
            Joined = joined;
            IsAtTheMouth = isAtTheMouth;
            Place = place;
        }

        public Watercourse Joined { get; }
        public bool IsAtTheMouth { get; }
        public GroundPoint Place { get; }
    }
}
