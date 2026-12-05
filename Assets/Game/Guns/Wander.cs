namespace ShallowWater.Game.Guns
{
    public readonly struct Wander
    {
        public Wander(double upRadians, double acrossRadians)
        {
            UpRadians = upRadians;
            AcrossRadians = acrossRadians;
        }

        public double UpRadians { get; }
        public double AcrossRadians { get; }

        public Wander Risen(double radians)
        {
            return new Wander(UpRadians + radians, AcrossRadians);
        }
    }
}
