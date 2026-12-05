using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class BoltAction
    {
        private const int RoundSides = 12;
        private const int MagazineSides = 4;
        private const double ReceiverRadiusMetres = 0.0135;
        private const double BreechRadiusMetres = 0.0105;
        private const double MuzzleRadiusMetres = 0.008;
        private const double ForeEndRadiusMetres = 0.018;
        private const double CockingPieceRadiusMetres = 0.008;
        private const double BoltHandleRadiusMetres = 0.004;
        private const double BoltKnobRadiusMetres = 0.009;
        private const double MagazineRadiusMetres = 0.013;
        private const double Bore = RifleShapes.BoreAboveTheButtMetres;
        private static readonly WorldPoint Wrist = new WorldPoint(0, 0.0, 0.42);
        private static readonly WorldPoint ForeEndTip = new WorldPoint(0, 0.012, 0.78);
        private static readonly WorldPoint CockingPiece = new WorldPoint(0, Bore, 0.33);
        private static readonly WorldPoint ReceiverBack = new WorldPoint(0, Bore, 0.355);
        private static readonly WorldPoint ReceiverFront = new WorldPoint(0, Bore, 0.5);
        private static readonly WorldPoint Muzzle = new WorldPoint(0, Bore, RifleShapes.MuzzleFromTheButtMetres);
        private static readonly WorldPoint BoltRoot = new WorldPoint(0.012, 0.034, 0.385);
        private static readonly WorldPoint BoltKnob = new WorldPoint(0.04, 0.02, 0.38);
        private static readonly WorldPoint MagazineMouth = new WorldPoint(0, -0.01, 0.46);
        private static readonly WorldPoint MagazineFloor = new WorldPoint(0, -0.05, 0.46);
        private static readonly double[] BarrelRadiiMetres = { BreechRadiusMetres, MuzzleRadiusMetres };

        public static void FitTo(SurfaceShapes rifle)
        {
            rifle.Add(Surface.GunStock, Tube.Along(new[] { Wrist, ForeEndTip }, ForeEndRadiusMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { CockingPiece, ReceiverBack }, CockingPieceRadiusMetres, RoundSides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { ReceiverBack, ReceiverFront }, ReceiverRadiusMetres, RoundSides));
            rifle.Add(Surface.GunMetal, TaperedTube.Along(new[] { ReceiverFront, Muzzle }, BarrelRadiiMetres, RoundSides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { BoltRoot, BoltKnob }, BoltHandleRadiusMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Ball.Of(BoltKnob, BoltKnobRadiusMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { MagazineMouth, MagazineFloor }, MagazineRadiusMetres, MagazineSides));
        }
    }
}
