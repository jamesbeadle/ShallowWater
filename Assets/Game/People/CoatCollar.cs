using System;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class CoatCollar
    {
        private const double OpenRadians = 0.45;
        private const double FoldMetres = 0.428;
        private const double ProudMetres = 0.012;
        private const double OnTheCloth = 0;
        private const int Columns = 24;
        private static readonly WorldPoint Waist = new WorldPoint(0, 0, 0);
        private static readonly double[] FallHeights = { 0.338, 0.36, 0.38, 0.4, CoatCut.CollarMetres };

        private static readonly BodyForm Stand = new BodyForm(new[]
        {
            new BodySection(CoatCut.CollarMetres, 0.082, 0.084, 0.086), new BodySection(FoldMetres, 0.076, 0.078, 0.08)
        });

        public static void Fold(SurfaceShapes torso, Outfit outfit)
        {
            var from = CoatCut.FaceForward + OpenRadians;
            var to = from + 2 * (Math.PI - OpenRadians);
            var fall = FallHeights.Select(height => new DrapeRow(height, from, to)).ToArray();
            torso.Add(outfit.Coat, Drape.Over(CoatCut.Form, fall, ProudMetres, Columns));
            var stand = new BodyReach(CoatCut.CollarMetres, FoldMetres, 1);
            torso.Add(outfit.Coat, Stand.Layer(Waist, Turn.Through(from, to, Columns), stand, OnTheCloth));
        }
    }
}
