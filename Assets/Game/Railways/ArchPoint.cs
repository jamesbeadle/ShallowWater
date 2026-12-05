namespace ShallowWater.Game.Railways
{
    public readonly struct ArchPoint
    {
        public ArchPoint(double along, double heightMetres)
        {
            Along = along;
            HeightMetres = heightMetres;
        }

        public double Along { get; }
        public double HeightMetres { get; }
    }
}
