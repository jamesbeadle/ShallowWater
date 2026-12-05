using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class CoatBreast
    {
        private const double Front = CoatCut.FaceForward;
        private const double CentreBack = CoatCut.FaceBack;
        private const double LapelProudMetres = 0.011;
        private const double UnderLapelProudMetres = 0.009;
        private const double NeckclothProudMetres = 0.003;
        private const double ButtonRadiusMetres = 0.011;
        private const double ButtonProudMetres = 0.008;
        private const double ButtonSpreadRadians = 0.4;
        private const int Columns = 14;
        private const int LapelColumns = 4;
        private static readonly double[] ClosedHeights = { 0, 0.05, 0.1, 0.15, 0.2 };
        private static readonly double[] ButtonHeights = { 0.03, 0.11, 0.19 };

        private static readonly DrapeRow[] Neckline =
        {
            new DrapeRow(0.24, Front - 0.25, CentreBack), new DrapeRow(0.28, Front - 0.02, CentreBack), new DrapeRow(0.32, Front + 0.12, CentreBack),
            new DrapeRow(0.355, Front + 0.22, CentreBack), new DrapeRow(0.385, Front + 0.3, CentreBack), new DrapeRow(0.405, Front + 0.34, CentreBack)
        };

        private static readonly DrapeRow[] Lapel =
        {
            new DrapeRow(0.2, Front - 0.42, Front - 0.34), new DrapeRow(0.25, Front - 0.24, Front), new DrapeRow(0.3, Front + 0.04, Front + 0.34),
            new DrapeRow(0.34, Front + 0.16, Front + 0.56), new DrapeRow(0.365, Front + 0.24, Front + 0.62)
        };

        private static readonly DrapeRow[] UnderLapel =
        {
            new DrapeRow(0.27, Front - 0.12, Front - 0.02), new DrapeRow(0.3, Front - 0.34, Front - 0.06),
            new DrapeRow(0.34, Front - 0.56, Front - 0.16), new DrapeRow(0.365, Front - 0.62, Front - 0.24)
        };

        private static readonly DrapeRow[] Neckcloth =
        {
            new DrapeRow(0.22, Front - 0.25, Front - 0.15), new DrapeRow(0.27, Front - 0.2, Front + 0.12), new DrapeRow(0.32, Front - 0.2, Front + 0.2),
            new DrapeRow(0.36, Front - 0.3, Front + 0.3), new DrapeRow(0.4, Front - 0.5, Front + 0.5)
        };

        public static void Close(SurfaceShapes torso, Outfit outfit)
        {
            var closed = ClosedHeights.Select(height => new DrapeRow(height, Front - outfit.FrontOverlapRadians, CentreBack));
            var overlap = closed.Concat(Neckline).ToArray();
            torso.Add(outfit.Coat, Drape.Over(CoatCut.Form, overlap, CoatCut.OverlapProudMetres, Columns));
            torso.Add(outfit.Coat, Drape.Over(CoatCut.Form, Lapel, LapelProudMetres, LapelColumns));
            torso.Add(outfit.Coat, Drape.Over(CoatCut.Form, UnderLapel, UnderLapelProudMetres, LapelColumns));
            var neckcloth = outfit.HasAScarf ? Surface.Scarf : Surface.Shirt;
            torso.Add(neckcloth, Drape.Over(CoatCut.Form, Neckcloth, NeckclothProudMetres, LapelColumns));
            foreach (var height in ButtonHeights) Button(torso, outfit, height);
        }

        public static void Button(SurfaceShapes cloth, Outfit outfit, double heightMetres)
        {
            var spread = outfit.IsDoubleBreasted ? ButtonSpreadRadians : 0;
            var nearer = CoatCut.Form.PlaceAt(heightMetres, Front + spread, ButtonProudMetres);
            cloth.Add(Surface.Buttons, CoatButton.At(nearer, ButtonRadiusMetres));
            if (!outfit.IsDoubleBreasted) return;
            var further = CoatCut.Form.PlaceAt(heightMetres, Front - spread, ButtonProudMetres);
            cloth.Add(Surface.Buttons, CoatButton.At(further, ButtonRadiusMetres));
        }
    }
}
