using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Walking
{
    public static class Momentum
    {
        public const double GatherMetresPerSecondSquared = 4.5;
        public const double CheckMetresPerSecondSquared = 8;

        public static GroundPoint Gathered(GroundPoint velocity, GroundPoint wanted, double seconds)
        {
            var change = wanted - velocity;
            var isChecking = wanted.Dot(velocity) < velocity.Dot(velocity);
            var rate = isChecking ? CheckMetresPerSecondSquared : GatherMetresPerSecondSquared;
            var most = rate * seconds;
            var isWithinReach = change.Length <= most;
            return isWithinReach ? wanted : velocity + change.Normalised * most;
        }
    }
}
