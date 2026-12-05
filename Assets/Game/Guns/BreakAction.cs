using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class BreakAction
    {
        public const double BreechRadiusMetres = 0.0125;
        private const double MuzzleRadiusMetres = 0.009;
        private const double FrameRadiusMetres = 0.023;
        private const double ForeEndRadiusMetres = 0.017;
        private const double HammerRadiusMetres = 0.004;
        private const double LeverRadiusMetres = 0.003;
        private const int SmallSides = 6;
        private const double Bore = RifleShapes.BoreAboveTheButtMetres;
        private static readonly WorldPoint FrameBack = new WorldPoint(0, 0.008, 0.39);
        private static readonly WorldPoint FrameFront = new WorldPoint(0, 0.012, 0.49);
        private static readonly WorldPoint ForeEndTip = new WorldPoint(0, 0.012, 0.72);
        private static readonly WorldPoint Breech = new WorldPoint(0, Bore, 0.44);
        private static readonly WorldPoint Muzzle = new WorldPoint(0, Bore, RifleShapes.MuzzleFromTheButtMetres);
        private static readonly WorldPoint HammerPivot = new WorldPoint(0.016, 0.03, 0.405);
        private static readonly WorldPoint HammerSpur = new WorldPoint(0.016, 0.058, 0.385);
        private static readonly WorldPoint LeverPivot = new WorldPoint(0, 0.046, 0.425);
        private static readonly WorldPoint LeverThumbPiece = new WorldPoint(0.009, 0.048, 0.37);
        private static readonly double[] BarrelRadiiMetres = { BreechRadiusMetres, MuzzleRadiusMetres };

        public static void FitTo(SurfaceShapes rifle)
        {
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { FrameBack, FrameFront }, FrameRadiusMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunStock, Tube.Along(new[] { FrameFront, ForeEndTip }, ForeEndRadiusMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, TaperedTube.Along(new[] { Breech, Muzzle }, BarrelRadiiMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { HammerPivot, HammerSpur }, HammerRadiusMetres, SmallSides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { LeverPivot, LeverThumbPiece }, LeverRadiusMetres, SmallSides));
        }
    }
}
