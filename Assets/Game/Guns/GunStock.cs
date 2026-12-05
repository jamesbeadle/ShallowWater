using ShallowWater.Game.People;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class GunStock
    {
        private const int GuardSides = 6;
        private const double GuardRadiusMetres = 0.0025;
        private const double TriggerRadiusMetres = 0.002;
        private static readonly WorldPoint Butt = new WorldPoint(0, -0.03, 0);
        private static readonly WorldPoint Comb = new WorldPoint(0, -0.012, 0.2);
        private static readonly WorldPoint Wrist = new WorldPoint(0, 0.0, 0.42);
        private static readonly double[] RadiiMetres = { 0.055, 0.043, 0.027 };
        private static readonly Offset ButtPlateRadiiMetres = new Offset(0.05, 0.056, 0.004);
        private static readonly WorldPoint[] Guard =
        {
            new WorldPoint(0, -0.024, 0.335), new WorldPoint(0, -0.056, 0.35), new WorldPoint(0, -0.058, 0.395), new WorldPoint(0, -0.026, 0.425)
        };
        private static readonly WorldPoint[] Trigger = { new WorldPoint(0, -0.026, 0.385), new WorldPoint(0, -0.047, 0.378) };

        public static void FitTo(SurfaceShapes rifle)
        {
            rifle.Add(Surface.GunStock, TaperedTube.Along(new[] { Butt, Comb, Wrist }, RadiiMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Ball.Shaped(Butt, ButtPlateRadiiMetres, RifleShapes.Sides));
            rifle.Add(Surface.GunMetal, Tube.Along(Guard, GuardRadiusMetres, GuardSides));
            rifle.Add(Surface.GunMetal, Tube.Along(Trigger, TriggerRadiusMetres, GuardSides));
        }
    }
}
