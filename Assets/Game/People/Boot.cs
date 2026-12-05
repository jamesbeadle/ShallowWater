using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class Boot
    {
        private const double AnkleRadiusMetres = 0.05;
        private const double GroundMetres = -AskewForm.AnkleAboveTheSoleMetres;
        private const double TreadTopMetres = GroundMetres + 0.009;
        private const double WeltTopMetres = GroundMetres + 0.016;
        private const double WeltProudMetres = 0.004;
        private const double MiddleAheadMetres = 0.06;
        private const double HeelFrontMetres = -0.005;
        private const double TreadBackMetres = 0.035;
        private const double FullTurnRadians = 2 * Math.PI;
        private const int Sides = 20;
        private const int Rings = 10;
        private static readonly WorldPoint Ankle = new WorldPoint(0, 0, 0);
        private static readonly WorldPoint Middle = new WorldPoint(0, 0, MiddleAheadMetres);

        private static readonly BodyForm Upper = new BodyForm(new[]
        {
            new BodySection(-0.05, 0.128, 0.05, 0.128), new BodySection(-0.04, 0.13, 0.052, 0.13), new BodySection(-0.02, 0.126, 0.051, 0.127),
            new BodySection(-0.005, 0.112, 0.049, 0.124), new BodySection(0.01, 0.07, 0.047, 0.12), new BodySection(0.025, 0.035, 0.045, 0.115),
            new BodySection(0.045, 0.002, 0.038, 0.106)
        });

        public static SurfaceShapes Shaped()
        {
            var boot = new SurfaceShapes();
            boot.Add(Surface.Boots, Ball.Of(Ankle, AnkleRadiusMetres, AskewForm.LimbSides));
            boot.Add(Surface.Boots, Upper.Skin(Middle, Sides, Rings));
            var welt = Outline().ToList();
            boot.AddBlock(Surface.BootSoles, new GroundRing(welt), TreadTopMetres, WeltTopMetres);
            boot.AddBlock(Surface.BootSoles, new GroundRing(welt.Where(corner => corner.North >= TreadBackMetres)), GroundMetres, TreadTopMetres);
            boot.AddBlock(Surface.BootSoles, new GroundRing(welt.Where(corner => corner.North <= HeelFrontMetres)), GroundMetres, TreadTopMetres);
            BootLaces.Thread(boot);
            return boot;
        }

        private static IEnumerable<GroundPoint> Outline()
        {
            return Enumerable.Range(0, Sides).Select(corner =>
            {
                var around = FullTurnRadians * corner / Sides;
                var radius = Upper.RadiusAt(Upper.BottomMetres, around) + WeltProudMetres;
                return new GroundPoint(radius * Math.Cos(around), MiddleAheadMetres + radius * Math.Sin(around));
            });
        }
    }
}
