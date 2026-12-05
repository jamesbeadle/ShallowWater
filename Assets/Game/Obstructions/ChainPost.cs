using System;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Obstructions
{
    public static class ChainPost
    {
        private const double SetInTheGroundMetres = 0.3;
        private const double RingAboveTheBankMetres = 0.9;
        private const double RingFromThePostMetres = 0.13;
        private const double RingRadiusMetres = 0.055;
        private const double RingBarRadiusMetres = 0.012;
        private const int RingPoints = 12;
        private const int RingBarSides = 5;
        private const int Sides = 12;
        private const double FullTurnRadians = 2 * Math.PI;
        private static readonly ProfilePoint[] CastIron =
        {
            new ProfilePoint(0.14, 0), new ProfilePoint(0.14, 0.72), new ProfilePoint(0.11, 0.8), new ProfilePoint(0.095, 1.5),
            new ProfilePoint(0.125, 1.54), new ProfilePoint(0.125, 1.6), new ProfilePoint(0.1, 1.64), new ProfilePoint(0.105, 1.72),
            new ProfilePoint(0.07, 1.8), new ProfilePoint(0, 1.83),
        };

        public static WorldPoint Stand(SurfaceShapes surfaces, GroundPoint foot, GroundPoint towardsTheWater)
        {
            var sunk = new WorldPoint(foot.East, Heights.GroundMetres - SetInTheGroundMetres, foot.North);
            surfaces.Add(Surface.Iron, Lathe.Turned(sunk, CastIron, Sides));
            var eye = foot + towardsTheWater * RingFromThePostMetres;
            var ringCentre = new WorldPoint(eye.East, Heights.BankTopMetres + RingAboveTheBankMetres, eye.North);
            var outwards = new Offset(towardsTheWater.East, 0, towardsTheWater.North);
            var ring = Enumerable.Range(0, RingPoints).Select(point => RingPoint(ringCentre, outwards, FullTurnRadians * point / RingPoints));
            surfaces.Add(Surface.Iron, Tube.Around(ring.ToList(), RingBarRadiusMetres, RingBarSides));
            return ringCentre;
        }

        private static WorldPoint RingPoint(WorldPoint centre, Offset outwards, double turned)
        {
            var reach = outwards * (Math.Cos(turned) * RingRadiusMetres) + Offset.Up * (Math.Sin(turned) * RingRadiusMetres);
            return reach.From(centre);
        }
    }
}
