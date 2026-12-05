using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class FigureLimbs
    {
        private const double BootShaftRadiusMetres = 0.05;
        private const double BootShaftAboveTheAnkleMetres = 0.11;
        private const double Level = 0;
        private static readonly WorldPoint Joint = new WorldPoint(Level, Level, Level);
        private static readonly double[] ThighDepths = { 0, 0.1, 0.3, AskewForm.ThighMetres };
        private static readonly double[] ThighRadii = { 0.092, 0.09, 0.078, AskewForm.KneeRadiusMetres };
        private static readonly double[] ShinDepths = { 0, 0.12, 0.3, 0.405, 0.412 };
        private static readonly double[] ShinRadii = { AskewForm.KneeRadiusMetres, 0.07, 0.066, 0.065, 0.058 };
        private static readonly double[] UpperArmDepths = { 0, 0.1, 0.22, AskewForm.UpperArmMetres };
        private static readonly double[] UpperArmRadii = { 0.061, 0.06, 0.056, 0.053 };
        private static readonly double[] ForearmDepths = { 0, 0.08, 0.17, 0.175, 0.262, 0.266 };
        private static readonly double[] ForearmRadii = { 0.053, 0.052, 0.048, 0.052, 0.05, 0.04 };

        private static readonly ProfilePoint[] BootShaft =
        {
            new ProfilePoint(BootShaftRadiusMetres, -AskewForm.ShinMetres), new ProfilePoint(BootShaftRadiusMetres, -AskewForm.ShinMetres + BootShaftAboveTheAnkleMetres)
        };

        public static SurfaceShapes Thigh(Outfit outfit)
        {
            return Limb(outfit.Trousers, ThighDepths, ThighRadii);
        }

        public static SurfaceShapes Shin(Outfit outfit)
        {
            var shin = Limb(outfit.Trousers, ShinDepths, ShinRadii);
            shin.Add(outfit.Trousers, Ball.Of(Joint, AskewForm.KneeRadiusMetres, AskewForm.LimbSides));
            shin.Add(Surface.Boots, Lathe.Turned(Joint, BootShaft, AskewForm.LimbSides));
            return shin;
        }

        public static SurfaceShapes UpperArm(Outfit outfit)
        {
            var upperArm = Limb(outfit.Coat, UpperArmDepths, UpperArmRadii);
            upperArm.Add(outfit.Coat, Ball.Of(Joint, UpperArmRadii[0], AskewForm.LimbSides));
            return upperArm;
        }

        public static SurfaceShapes Forearm(Outfit outfit)
        {
            var forearm = Limb(outfit.Coat, ForearmDepths, ForearmRadii);
            forearm.Add(outfit.Coat, Ball.Of(Joint, ForearmRadii[0], AskewForm.LimbSides));
            return forearm;
        }

        private static SurfaceShapes Limb(Surface surface, double[] depthsMetres, double[] radiiMetres)
        {
            var path = Array.ConvertAll(depthsMetres, depth => new WorldPoint(Level, -depth, Level));
            var limb = new SurfaceShapes();
            limb.Add(surface, TaperedTube.Along(path, radiiMetres, AskewForm.LimbSides));
            return limb;
        }
    }
}
