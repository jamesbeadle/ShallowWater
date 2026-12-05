using System;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Boat
{
    public static class Ellum
    {
        private const double BladeHalfLengthMetres = 0.6;
        private const double BladeHalfThicknessMetres = 0.035;
        private static readonly Rise Blade = new Rise(-0.6, 0.55);
        private static readonly GroundPoint BladeCentre = new GroundPoint(BoatSides.Amidships, -BladeHalfLengthMetres);
        private const double RamsHeadHalfLengthMetres = 0.075;
        private const double RamsHeadHalfWidthMetres = 0.055;
        private static readonly Rise RamsHead = new Rise(0.3, 1.85);
        private static readonly GroundPoint RamsHeadCentre = new GroundPoint(BoatSides.Amidships, -RamsHeadHalfLengthMetres);
        private static readonly Rise[] IronStraps = { new Rise(0.05, 0.1), new Rise(0.42, 0.47) };
        private const double StrapProudMetres = 0.006;
        private static readonly double[] TurksHeadsMetres = { 1.5, 1.6 };
        private const double TurksHeadRadiusMetres = 0.1;
        private const double TurksHeadRopeMetres = 0.02;
        private const int TurksHeadPoints = 14;
        private const int RoundSides = 6;
        private const double TillerRadiusMetres = 0.032;
        private static readonly Offset[] TillerTurnedUpToClearTheHatches =
        {
            new Offset(0, 1.78, -0.1), new Offset(0, 1.8, 0.1), new Offset(0, 1.86, 0.5), new Offset(0, 1.98, 0.9),
            new Offset(0, 2.16, 1.3), new Offset(0, 2.38, 1.65)
        };
        private static readonly WorldPoint Stock = new WorldPoint(BoatSides.Amidships, AtTheWaterline, BoatSides.Amidships);
        private const double AtTheWaterline = 0;
        private const double FullTurnRadians = 2 * Math.PI;

        public static SurfaceShapes AboutTheStock()
        {
            var surfaces = new SurfaceShapes();
            var blade = Footprints.Oblong(BladeCentre, BoatSides.Ahead, BladeHalfLengthMetres, BladeHalfThicknessMetres);
            surfaces.AddBlock(Surface.Deck, blade, Blade.FootMetres, Blade.TopMetres);
            var strap = Footprints.Oblong(BladeCentre, BoatSides.Ahead, BladeHalfLengthMetres + StrapProudMetres, BladeHalfThicknessMetres + StrapProudMetres);
            foreach (var band in IronStraps) surfaces.AddBlock(Surface.BoatIron, strap, band.FootMetres, band.TopMetres);
            var ramsHead = Footprints.Oblong(RamsHeadCentre, BoatSides.Ahead, RamsHeadHalfLengthMetres, RamsHeadHalfWidthMetres);
            surfaces.AddSolid(Surface.Deck, ramsHead, RamsHead.FootMetres, RamsHead.TopMetres);
            foreach (var height in TurksHeadsMetres) TurksHead(surfaces, height);
            var tiller = TillerTurnedUpToClearTheHatches.Select(bend => bend.From(Stock)).ToList();
            surfaces.Add(Surface.Deck, Tube.Along(tiller, TillerRadiusMetres, RoundSides));
            return surfaces;
        }

        private static void TurksHead(SurfaceShapes surfaces, double height)
        {
            var loop = Enumerable.Range(0, TurksHeadPoints).Select(point =>
            {
                var around = FullTurnRadians * point / TurksHeadPoints;
                var reach = new Offset(TurksHeadRadiusMetres * Math.Cos(around), height, RamsHeadCentre.North + TurksHeadRadiusMetres * Math.Sin(around));
                return reach.From(Stock);
            });
            surfaces.Add(Surface.Rope, Tube.Around(loop.ToList(), TurksHeadRopeMetres, RoundSides));
        }
    }
}
