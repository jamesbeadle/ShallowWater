namespace ShallowWater.Game.Walking
{
    public readonly struct Travel
    {
        private const double Still = 0;
        private const double Level = 0;
        private const double Fresh = 0;

        public Travel(double speedMetresPerSecond, double turnRadiansPerSecond, double surgeMetresPerSecondSquared, double grade, double wind)
        {
            SpeedMetresPerSecond = speedMetresPerSecond;
            TurnRadiansPerSecond = turnRadiansPerSecond;
            SurgeMetresPerSecondSquared = surgeMetresPerSecondSquared;
            Grade = grade;
            Wind = wind;
        }

        public double SpeedMetresPerSecond { get; }
        public double TurnRadiansPerSecond { get; }
        public double SurgeMetresPerSecondSquared { get; }
        public double Grade { get; }
        public double Wind { get; }

        public static Travel OnTheLevel(double speedMetresPerSecond)
        {
            return new Travel(speedMetresPerSecond, Still, Still, Level, Fresh);
        }
    }
}
