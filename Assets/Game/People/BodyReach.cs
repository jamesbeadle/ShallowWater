namespace ShallowWater.Game.People
{
    public readonly struct BodyReach
    {
        public BodyReach(double bottomMetres, double topMetres, int rings)
        {
            BottomMetres = bottomMetres;
            TopMetres = topMetres;
            Rings = rings;
        }

        public double BottomMetres { get; }
        public double TopMetres { get; }
        public int Rings { get; }

        public double HeightOf(int ring)
        {
            return BottomMetres + (TopMetres - BottomMetres) * ring / Rings;
        }
    }
}
