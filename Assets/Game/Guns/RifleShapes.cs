using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class RifleShapes
    {
        public const int Sides = 8;
        public const double BoreAboveTheButtMetres = 0.032;
        public const double SightsAboveTheButtMetres = 0.06;
        public const double SightsAboveTheBoreMetres = SightsAboveTheButtMetres - BoreAboveTheButtMetres;
        public const double BarrelTopAboveTheButtMetres = BoreAboveTheButtMetres + BreakAction.BreechRadiusMetres;
        public const double MuzzleFromTheButtMetres = 1.08;
        private const double ForesightRadiusMetres = 0.002;
        private const double BacksightRadiusMetres = 0.003;
        private const double ForesightFromTheButtMetres = 1.06;
        private const double ForesightFootAboveTheButtMetres = 0.04;
        private static readonly WorldPoint ForesightFoot = new WorldPoint(0, ForesightFootAboveTheButtMetres, ForesightFromTheButtMetres);
        private static readonly WorldPoint ForesightTip = new WorldPoint(0, SightsAboveTheButtMetres, ForesightFromTheButtMetres);
        private static readonly WorldPoint BacksightLeft = new WorldPoint(-0.012, SightsAboveTheButtMetres - BacksightRadiusMetres, 0.5);
        private static readonly WorldPoint BacksightRight = new WorldPoint(0.012, SightsAboveTheButtMetres - BacksightRadiusMetres, 0.5);

        public static SurfaceShapes RookRifle()
        {
            var rifle = Sighted();
            BreakAction.FitTo(rifle);
            return rifle;
        }

        public static SurfaceShapes SportingRifle()
        {
            var rifle = Sighted();
            BoltAction.FitTo(rifle);
            GunSling.HangOn(rifle);
            TelescopeShapes.MountOn(rifle);
            return rifle;
        }

        private static SurfaceShapes Sighted()
        {
            var rifle = new SurfaceShapes();
            GunStock.FitTo(rifle);
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { ForesightFoot, ForesightTip }, ForesightRadiusMetres, Sides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { BacksightLeft, BacksightRight }, BacksightRadiusMetres, Sides));
            return rifle;
        }
    }
}
