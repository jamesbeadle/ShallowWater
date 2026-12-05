using System;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Walking
{
    public sealed class Walker
    {
        private const double FullTurnRadians = 2 * Math.PI;
        private const double AtOnce = 1;
        private const double Still = 0;
        private readonly Wind wind = new Wind();

        public Walker(GroundPoint position, double bearing)
        {
            Position = position;
            Bearing = bearing;
        }

        public GroundPoint Position { get; private set; }
        public double Bearing { get; private set; }
        public GroundPoint Velocity { get; private set; }
        public double TurnRadiansPerSecond { get; private set; }
        public double SurgeMetresPerSecondSquared { get; private set; }
        public double Grade { get; private set; }
        public double SpeedMetresPerSecond => Velocity.Length;
        public Travel Travel => new Travel(SpeedMetresPerSecond, TurnRadiansPerSecond, SurgeMetresPerSecondSquared, Grade, wind.Share);

        public void Stride(double seconds, GroundPoint wish, bool isRunning, Land land, Tether tether)
        {
            var speedBefore = SpeedMetresPerSecond;
            Grade = Slope.Along(land, Position, Bearing);
            var uphill = Grade * wish.Dot(GroundPoint.Facing(Bearing));
            var pace = isRunning ? WalkingPace.RunMetresPerSecond : WalkingPace.WalkMetresPerSecond;
            Velocity = Momentum.Gathered(Velocity, wish * (pace * Slope.PaceShare(uphill)), seconds);
            var held = tether.HeldBack(Position + Velocity * seconds);
            var stepped = land.Stepped(Position, held - Position);
            Velocity = (stepped - Position) * (1 / seconds);
            Position = stepped;
            Feel(seconds, speedBefore);
            Turn(seconds);
        }

        public void StandAt(GroundPoint place, double bearing)
        {
            Position = place;
            Bearing = bearing;
            Velocity = new GroundPoint(0, 0);
            TurnRadiansPerSecond = Still;
            SurgeMetresPerSecondSquared = Still;
        }

        private void Feel(double seconds, double speedBefore)
        {
            var gained = (SpeedMetresPerSecond - speedBefore) / seconds;
            var surge = Math.Clamp(gained, -Momentum.CheckMetresPerSecondSquared, Momentum.GatherMetresPerSecondSquared);
            var eased = Math.Min(AtOnce, WalkingPace.SurgeEasePerSecond * seconds);
            SurgeMetresPerSecondSquared += (surge - SurgeMetresPerSecondSquared) * eased;
            wind.Draw(seconds, SpeedMetresPerSecond);
        }

        private void Turn(double seconds)
        {
            TurnRadiansPerSecond = Still;
            var isMoving = SpeedMetresPerSecond > WalkingPace.StandingStillMetresPerSecond;
            if (!isMoving) return;
            var remaining = Math.IEEERemainder(Velocity.Bearing - Bearing, FullTurnRadians);
            var most = WalkingPace.TurnAtMostRadiansPerSecond * seconds;
            var turned = Math.Clamp(remaining * Math.Min(AtOnce, WalkingPace.TurnPerSecond * seconds), -most, most);
            Bearing += turned;
            TurnRadiansPerSecond = turned / seconds;
        }
    }
}
