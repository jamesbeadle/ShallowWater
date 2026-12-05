namespace ShallowWater.Game.People
{
    public readonly struct DrapeWeave
    {
        public DrapeWeave(double proudMetres, int columns)
        {
            ProudMetres = proudMetres;
            Columns = columns;
        }

        public double ProudMetres { get; }
        public int Columns { get; }
    }
}
