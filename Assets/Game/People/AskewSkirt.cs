using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class AskewSkirt
    {
        private const double UnderTheOverlapMetres = -0.004;
        private const double PocketFlapHalfSpreadRadians = 0.3;
        private const double PocketFlapProudMetres = 0.012;
        private const double PocketFlapTopMetres = -0.07;
        private const double PocketFlapBottomMetres = -0.125;
        private const double ButtonMetres = -0.05;
        private const double ClothThicknessMetres = 0.003;
        private const double AtTheWaist = 0;
        private const int Rings = 10;
        private const int FlapColumns = 5;
        private static readonly WorldPoint Waist = new WorldPoint(0, 0, 0);

        public static SurfaceShapes Hung(FigureSide side, Outfit outfit)
        {
            var isTheOverlappingSide = side == FigureSide.Left;
            var proud = isTheOverlappingSide ? CoatCut.OverlapProudMetres : UnderTheOverlapMetres;
            var from = isTheOverlappingSide ? CoatCut.FaceForward - outfit.FrontOverlapRadians : CoatCut.FaceBack;
            var to = isTheOverlappingSide ? CoatCut.FaceBack : CoatCut.FaceForward + 2 * Math.PI;
            var skirt = new SurfaceShapes();
            var hang = new BodyReach(-outfit.SkirtMetres, AtTheWaist, Rings);
            var round = Turn.Through(from, to, CoatCut.Sides / 2);
            skirt.Add(outfit.Coat, CoatCut.Form.Layer(Waist, round, hang, proud));
            skirt.Add(outfit.Coat, Scaled.InsideOut(CoatCut.Form.Layer(Waist, round, hang, proud - ClothThicknessMetres)));
            skirt.Add(outfit.Coat, PocketFlap(isTheOverlappingSide ? CoatCut.FaceLeft : CoatCut.FaceRight));
            if (isTheOverlappingSide && outfit.IsDoubleBreasted) CoatBreast.Button(skirt, outfit, ButtonMetres);
            return skirt;
        }

        private static Shape PocketFlap(double centre)
        {
            var from = centre - PocketFlapHalfSpreadRadians;
            var to = centre + PocketFlapHalfSpreadRadians;
            var flap = new[] { new DrapeRow(PocketFlapBottomMetres, from, to), new DrapeRow(PocketFlapTopMetres, from, to) };
            return Drape.Over(CoatCut.Form, flap, PocketFlapProudMetres, FlapColumns);
        }
    }
}
