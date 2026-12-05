namespace ShallowWater.Game.Ground
{
    public readonly struct LineCrossing
    {
        public LineCrossing(double along, double sine)
        {
            Along = along;
            Sine = sine;
        }

        public double Along { get; }
        public double Sine { get; }
    }
}
