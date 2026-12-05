namespace ShallowWater.Game.People
{
    public readonly struct DrapeRow
    {
        public DrapeRow(double heightMetres, double fromRadians, double toRadians)
        {
            HeightMetres = heightMetres;
            FromRadians = fromRadians;
            ToRadians = toRadians;
        }

        public double HeightMetres { get; }
        public double FromRadians { get; }
        public double ToRadians { get; }

        public double AroundAt(double share)
        {
            return FromRadians + (ToRadians - FromRadians) * share;
        }

        public DrapeRow Mirrored(double aboutRadians)
        {
            return new DrapeRow(HeightMetres, 2 * aboutRadians - ToRadians, 2 * aboutRadians - FromRadians);
        }
    }
}
