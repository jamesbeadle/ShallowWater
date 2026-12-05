using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public sealed class Bullet
    {
        private const double GravityMetresPerSecondSquared = 9.81;
        private static readonly Offset Gravity = Offset.Up * -GravityMetresPerSecondSquared;

        private readonly Round round;
        private readonly double carryMetres;
        private Offset velocity;

        public Bullet(Round round, WorldPoint muzzle, Offset along, double carryMetres)
        {
            this.round = round;
            this.carryMetres = carryMetres;
            Position = muzzle;
            velocity = along.Normalised * round.MuzzleMetresPerSecond;
        }

        public WorldPoint Position { get; private set; }
        public double FlownMetres { get; private set; }
        public double FlownSeconds { get; private set; }
        public bool IsSpent => FlownMetres >= carryMetres;
        public double MetresPerSecond => velocity.Length;
        public Offset Blow => velocity * round.BulletKilograms;

        public Flight Fly(double seconds)
        {
            var from = Position;
            var slowing = velocity * (-round.DragPerMetre * MetresPerSecond);
            velocity += (slowing + Gravity) * seconds;
            var flown = velocity * seconds;
            Position = flown.From(from);
            FlownMetres += flown.Length;
            FlownSeconds += seconds;
            return new Flight(from, Position);
        }
    }
}
