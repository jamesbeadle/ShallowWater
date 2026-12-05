using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class BootLaces
    {
        private const double HalfWidthMetres = 0.013;
        private const double LaceRadiusMetres = 0.0022;
        private const double FrontOfTheShaftMetres = 0.052;
        private const double LeanBackMetres = 0.1;
        private const int Sides = 5;
        private static readonly double[] Heights = { 0.012, 0.03, 0.048, 0.066, 0.084 };

        public static void Thread(SurfaceShapes boot)
        {
            for (var crossing = 0; crossing < Heights.Length; crossing++)
            {
                var height = Heights[crossing];
                var ahead = FrontOfTheShaftMetres - height * LeanBackMetres;
                var slant = crossing % 2 == 0 ? LaceRadiusMetres : -LaceRadiusMetres;
                var lace = new[] { new WorldPoint(-HalfWidthMetres, height - slant, ahead), new WorldPoint(HalfWidthMetres, height + slant, ahead) };
                boot.Add(Surface.Laces, Tube.Along(lace, LaceRadiusMetres, Sides));
            }
        }
    }
}
