namespace ShallowWater.Game.Houses
{
    public readonly struct FarmhouseSize
    {
        public FarmhouseSize(double lengthMetres, double depthMetres, int bays)
        {
            LengthMetres = lengthMetres;
            DepthMetres = depthMetres;
            Bays = bays;
        }

        public double LengthMetres { get; }
        public double DepthMetres { get; }
        public int Bays { get; }
    }
}
