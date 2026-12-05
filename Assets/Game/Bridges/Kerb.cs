namespace ShallowWater.Game.Bridges
{
    public readonly struct Kerb
    {
        public Kerb(double acrossMetres, double heightMetres)
        {
            AcrossMetres = acrossMetres;
            HeightMetres = heightMetres;
        }

        public double AcrossMetres { get; }
        public double HeightMetres { get; }
    }
}
