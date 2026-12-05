namespace ShallowWater.Game.Shapes
{
    public readonly struct Scantling
    {
        public Scantling(double widthMetres, double depthMetres)
        {
            WidthMetres = widthMetres;
            DepthMetres = depthMetres;
        }

        public double WidthMetres { get; }
        public double DepthMetres { get; }

        public static Scantling Square(double sideMetres)
        {
            return new Scantling(sideMetres, sideMetres);
        }
    }
}
