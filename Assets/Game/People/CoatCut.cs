using System;

namespace ShallowWater.Game.People
{
    public static class CoatCut
    {
        public const double FaceRight = 0;
        public const double FaceForward = Math.PI / 2;
        public const double FaceLeft = Math.PI;
        public const double FaceBack = 3 * Math.PI / 2;
        public const double CollarMetres = 0.41;
        public const double OverlapProudMetres = 0.005;
        public const int Sides = 28;

        public static readonly BodyForm Form = new BodyForm(new[]
        {
            new BodySection(-0.6, 0.185, 0.24, 0.185), new BodySection(-0.4, 0.17, 0.222, 0.17), new BodySection(-0.2, 0.15, 0.2, 0.148),
            new BodySection(-0.06, 0.135, 0.18, 0.132), new BodySection(0, 0.128, 0.172, 0.125), new BodySection(0.07, 0.133, 0.177, 0.129),
            new BodySection(0.15, 0.144, 0.188, 0.136), new BodySection(0.23, 0.151, 0.197, 0.144), new BodySection(0.29, 0.146, 0.2, 0.146),
            new BodySection(0.33, 0.132, 0.2, 0.14), new BodySection(0.352, 0.116, 0.186, 0.128), new BodySection(0.372, 0.096, 0.13, 0.108),
            new BodySection(0.392, 0.08, 0.09, 0.088),
            new BodySection(CollarMetres, 0.07, 0.072, 0.074)
        });
    }
}
