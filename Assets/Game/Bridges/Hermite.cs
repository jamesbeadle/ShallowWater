using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Bridges
{
    public static class Hermite
    {
        private const double Twice = 2;
        private const double Thrice = 3;

        public static GroundPoint At(GroundPoint from, GroundPoint leaving, GroundPoint to, GroundPoint arriving, double share)
        {
            var squared = share * share;
            var cubed = squared * share;
            var fromWeight = Twice * cubed - Thrice * squared + 1;
            var leavingWeight = cubed - Twice * squared + share;
            var toWeight = Thrice * squared - Twice * cubed;
            var arrivingWeight = cubed - squared;
            return from * fromWeight + leaving * leavingWeight + to * toWeight + arriving * arrivingWeight;
        }
    }
}
