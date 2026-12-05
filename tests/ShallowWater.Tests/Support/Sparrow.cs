using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;

namespace ShallowWater.Tests
{
    public static class Sparrow
    {
        public const double HeadingNorth = 0;
        public const double RudderAmidships = 0;
        public static readonly GroundPoint Berth = new GroundPoint(0, 0);

        public static BoatMotion Lying()
        {
            return new BoatMotion(Berth, HeadingNorth);
        }

        public static BoatMotion After(double seconds, ThrottleNotch notch, double rudder)
        {
            var boat = Lying();
            Ticks.For(seconds, step => boat.Advance(step, notch, rudder, BoatForces.None));
            return boat;
        }

        public static BoatMotion Pushed(double seconds, BoatForces push)
        {
            var boat = Lying();
            Ticks.For(seconds, step => boat.Advance(step, ThrottleNotch.Stop, RudderAmidships, push));
            return boat;
        }
    }
}
