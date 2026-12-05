using System;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewScarf
    {
        private const double WrapMetres = 0.421;
        private const double ThicknessMetres = 0.017;
        private const int WrapCorners = 16;
        private const double FullTurnRadians = 2 * Math.PI;
        private static readonly Offset WrapRadii = new Offset(0.069, 0, 0.072);

        public static void Wrap(SurfaceShapes torso)
        {
            var loop = Enumerable.Range(0, WrapCorners).Select(corner =>
            {
                var around = FullTurnRadians * corner / WrapCorners;
                return new WorldPoint(WrapRadii.Eastward * Math.Cos(around), WrapMetres, WrapRadii.Northward * Math.Sin(around));
            }).ToList();
            torso.Add(Surface.Scarf, Tube.Around(loop, ThicknessMetres, AskewForm.FeatureSides));
        }
    }
}
