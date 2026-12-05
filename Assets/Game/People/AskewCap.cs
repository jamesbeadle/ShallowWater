using System;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewCap
    {
        private const double PulledDownRadians = 0.09;
        private const double PeakDroopRadians = 0.2;
        private const double PeakForwardMetres = 0.062;
        private const double PeakHalfWidthMetres = 0.084;
        private const double PeakMetres = 0.2;
        private const double PeakRootForwardMetres = 0.092;
        private const double PeakThicknessMetres = 0.007;
        private const int PeakCorners = 9;
        private const int Sides = 24;
        private const int Rings = 14;
        private static readonly WorldPoint Neck = new WorldPoint(0, 0, 0);
        private static readonly WorldPoint Nape = new WorldPoint(0, PeakMetres, -0.1);
        private static readonly WorldPoint PeakRoot = new WorldPoint(0, PeakMetres, PeakRootForwardMetres);

        private static readonly BodyForm Crown = new BodyForm(new[]
        {
            new BodySection(0.2, 0.1, 0.077, 0.094), new BodySection(0.206, 0.11, 0.085, 0.099), new BodySection(0.22, 0.121, 0.093, 0.103),
            new BodySection(0.238, 0.124, 0.094, 0.102), new BodySection(0.256, 0.116, 0.088, 0.096), new BodySection(0.268, 0.098, 0.076, 0.084),
            new BodySection(0.276, 0.06, 0.046, 0.05), new BodySection(0.279, 0, 0, 0)
        });

        public static void Wear(SurfaceShapes head)
        {
            head.Add(Surface.Cap, PulledDown(Crown.Skin(Neck, Sides, Rings)));
            var outline = Peak();
            var top = PeakMetres + PeakThicknessMetres;
            var faces = new[] { Extrusion.Walls(outline, PeakMetres, top), Extrusion.Roof(outline, top), Extrusion.Floor(outline, PeakMetres) };
            foreach (var face in faces) head.Add(Surface.Cap, PulledDown(Scaled.TippedForward(face, PeakRoot, PeakDroopRadians)));
        }

        private static Shape PulledDown(Shape worn)
        {
            return Scaled.TippedForward(worn, Nape, PulledDownRadians);
        }

        private static GroundRing Peak()
        {
            var corners = Enumerable.Range(0, PeakCorners).Select(corner =>
            {
                var around = Math.PI * corner / (PeakCorners - 1) - Math.PI / 2;
                return new GroundPoint(PeakHalfWidthMetres * Math.Sin(around), PeakRootForwardMetres + PeakForwardMetres * Math.Cos(around));
            });
            return new GroundRing(corners);
        }
    }
}
