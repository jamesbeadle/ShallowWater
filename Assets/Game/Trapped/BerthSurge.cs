using ShallowWater.Game.Boat;

namespace ShallowWater.Game.Trapped
{
    public sealed class BerthSurge
    {
        private const double NoPull = 0;

        private readonly SurgeOnTheLines surge;
        private readonly BoatMotion nearestThePassing;

        public BerthSurge(double slackMetres, BoatMotion nearestThePassing)
        {
            surge = new SurgeOnTheLines(slackMetres);
            this.nearestThePassing = nearestThePassing;
        }

        public double Metres => surge.Metres;
        public double MetresPerSecond => surge.MetresPerSecond;
        public bool IsStill => surge.IsStill;

        public void Range(double seconds, BoatMotion passing)
        {
            var isPassingClose = nearestThePassing.Position.DistanceTo(passing.Position) < LineSurge.ReachMetres;
            if (!isPassingClose && surge.IsStill) return;
            var pull = isPassingClose ? LineSurge.PullAlong(nearestThePassing, passing) : NoPull;
            surge.Advance(seconds, pull);
        }

        public void Knock(double metresPerSecond)
        {
            surge.Knock(metresPerSecond);
        }
    }
}
