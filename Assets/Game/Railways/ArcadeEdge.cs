namespace ShallowWater.Game.Railways
{
    public readonly struct ArcadeEdge
    {
        public ArcadeEdge(double along, double skew)
        {
            Along = along;
            Skew = skew;
        }

        public double Along { get; }
        public double Skew { get; }

        public double AlongAt(double across)
        {
            return Along + Skew * across;
        }

        public TrackPoint At(double across, double heightMetres)
        {
            return new TrackPoint(AlongAt(across), across, heightMetres);
        }
    }
}
