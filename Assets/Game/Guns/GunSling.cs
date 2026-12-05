using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class GunSling
    {
        private const int Sides = 4;
        private const int SwivelSides = 6;
        private const double StrapRadiusMetres = 0.007;
        private const double SwivelRadiusMetres = 0.003;
        private static readonly WorldPoint ButtSwivelEye = new WorldPoint(0, -0.07, 0.09);
        private static readonly WorldPoint ButtSwivel = new WorldPoint(0, -0.085, 0.09);
        private static readonly WorldPoint Belly = new WorldPoint(0, -0.1, 0.4);
        private static readonly WorldPoint ForeEndSwivel = new WorldPoint(0, -0.022, 0.72);
        private static readonly WorldPoint ForeEndSwivelEye = new WorldPoint(0, -0.006, 0.72);

        public static void HangOn(SurfaceShapes rifle)
        {
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { ButtSwivelEye, ButtSwivel }, SwivelRadiusMetres, SwivelSides));
            rifle.Add(Surface.GunMetal, Tube.Along(new[] { ForeEndSwivelEye, ForeEndSwivel }, SwivelRadiusMetres, SwivelSides));
            rifle.Add(Surface.GunSling, Tube.Along(new[] { ButtSwivel, Belly, ForeEndSwivel }, StrapRadiusMetres, Sides));
        }
    }
}
