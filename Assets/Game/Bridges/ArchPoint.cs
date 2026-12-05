namespace ShallowWater.Game.Bridges
{
    public readonly struct ArchPoint
    {
        public ArchPoint(double fromTheCrownMetres, double heightMetres, double alongTheArcMetres)
        {
            FromTheCrownMetres = fromTheCrownMetres;
            HeightMetres = heightMetres;
            AlongTheArcMetres = alongTheArcMetres;
        }

        public double FromTheCrownMetres { get; }
        public double HeightMetres { get; }
        public double AlongTheArcMetres { get; }
        public double AcrossMetres => BridgeForm.CrownAcrossMetres + FromTheCrownMetres;
    }
}
