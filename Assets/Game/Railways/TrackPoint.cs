namespace ShallowWater.Game.Railways
{
    public readonly struct TrackPoint
    {
        public TrackPoint(double along, double across, double heightMetres)
        {
            Along = along;
            Across = across;
            HeightMetres = heightMetres;
        }

        public double Along { get; }
        public double Across { get; }
        public double HeightMetres { get; }

        public TrackPoint Skewed(double skew)
        {
            return new TrackPoint(Along + skew * Across, Across, HeightMetres);
        }
    }
}
