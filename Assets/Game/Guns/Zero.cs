using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Guns
{
    public static class Zero
    {
        private const double StepSeconds = 0.001;
        private static readonly WorldPoint Muzzle = new WorldPoint(0, 0, 0);

        public static double ElevationRadians(Round round, double sightsAboveTheBoreMetres, double zeroMetres)
        {
            var fallMetres = FallOver(round, zeroMetres);
            return Math.Atan((fallMetres + sightsAboveTheBoreMetres) / zeroMetres);
        }

        public static double FallOver(Round round, double metres)
        {
            var bullet = new Bullet(round, Muzzle, Offset.North, metres);
            while (!bullet.IsSpent) bullet.Fly(StepSeconds);
            var position = bullet.Position;
            return Muzzle.Height - position.Height;
        }
    }
}
