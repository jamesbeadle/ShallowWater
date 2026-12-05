using System;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewEars
    {
        private const double OutMetres = 0.079;
        private const double StandsOffMetres = 0.004;
        private const double MiddleMetres = 0.141;
        private const double BehindMetres = -0.006;
        private const double HalfHeightMetres = 0.027;
        private const double HalfDepthMetres = 0.016;
        private const double RimMetres = 0.0028;
        private const double FullTurnRadians = 2 * Math.PI;
        private const int RimCorners = 12;
        private const int Sides = 8;
        private static readonly double[] Sidedness = { 1, -1 };
        private static readonly Offset ShellShape = new Offset(0.0045, HalfHeightMetres, HalfDepthMetres);
        private static readonly Offset LobeShape = new Offset(0.005, 0.009, 0.0075);

        public static void Hang(SurfaceShapes head)
        {
            foreach (var side in Sidedness) Ear(head, side);
        }

        private static void Ear(SurfaceShapes head, double side)
        {
            var middle = new WorldPoint(side * OutMetres, MiddleMetres, BehindMetres);
            head.Add(Surface.Skin, Ball.Shaped(middle, ShellShape, Sides));
            var rim = Enumerable.Range(0, RimCorners).Select(corner => OnTheRim(side, FullTurnRadians * corner / RimCorners)).ToList();
            head.Add(Surface.Skin, Tube.Around(rim, RimMetres, Sides));
            var lobe = new WorldPoint(side * OutMetres, MiddleMetres - HalfHeightMetres + LobeShape.Upward / 2, BehindMetres + LobeShape.Northward);
            head.Add(Surface.Skin, Ball.Shaped(lobe, LobeShape, Sides));
        }

        private static WorldPoint OnTheRim(double side, double around)
        {
            var behind = -Math.Cos(around);
            var standsOff = StandsOffMetres * Math.Max(0, behind);
            return new WorldPoint(side * (OutMetres + standsOff), MiddleMetres + HalfHeightMetres * Math.Sin(around), BehindMetres - HalfDepthMetres * behind);
        }
    }
}
