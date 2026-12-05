using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Tests
{
    public static class Waters
    {
        public const double RiverWidthMetres = 20;
        public const double BrookWidthMetres = 2;
        public const double BrookMeetsTheRiverAtNorth = 300;
        private const double StepMetres = 10;
        private const int Steps = 60;
        private const double BrookLengthMetres = 200;

        public static Watercourse RiverRunningNorth()
        {
            var points = Enumerable.Range(0, Steps + 1).Select(step => new GroundPoint(0, step * StepMetres));
            return new Watercourse(LineKinds.River, new GroundLine(points), RiverWidthMetres);
        }

        public static Watercourse BrookFromTheEast()
        {
            var steps = (int)(BrookLengthMetres / StepMetres);
            var points = Enumerable.Range(0, steps + 1).Select(step => new GroundPoint(step * StepMetres, BrookMeetsTheRiverAtNorth));
            return new Watercourse(LineKinds.Brook, new GroundLine(points), BrookWidthMetres);
        }

        public static GroundLine CurvingLeft(double radiusMetres)
        {
            var points = new List<GroundPoint>();
            for (var step = 0; step <= Steps; step++)
            {
                var angle = step * StepMetres / radiusMetres;
                points.Add(new GroundPoint(radiusMetres * (System.Math.Cos(angle) - 1), radiusMetres * System.Math.Sin(angle)));
            }
            return new GroundLine(points);
        }
    }
}
