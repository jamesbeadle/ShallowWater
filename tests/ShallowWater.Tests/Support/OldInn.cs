using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Tests
{
    public static class OldInn
    {
        public const double PlotLengthMetres = 16;
        public const double FrontageMetres = 13;
        public const double NameBoardWidthMetres = 4;
        private const double PlotDepthMetres = 9.5;
        private const double EavesMetres = 6.3;
        private const double BoardWidthMetres = 0.95;
        private const double BoardHeightMetres = 1.2;
        private const double NameBoardHeightMetres = 0.46;
        private const int FirstCoat = 0;
        private const string Name = "The Plough";
        private static readonly double[] OneTriangle = { 0.1, 0.1, 0.8, 0.1, 0.4, 0.9 };

        public static InnSite WithAYard()
        {
            return Site(true);
        }

        public static InnSite WithoutAYard()
        {
            return Site(false);
        }

        private static InnSite Site(bool hasYard)
        {
            var corners = new[] { new GroundPoint(0, 0), new GroundPoint(PlotLengthMetres, 0), new GroundPoint(PlotLengthMetres, -PlotDepthMetres), new GroundPoint(0, -PlotDepthMetres) };
            var look = new InnLook(Surface.Limewash, Surface.RoofTiles, FrontageMetres, EavesMetres);
            var picture = Board(BoardWidthMetres, BoardHeightMetres, Surface.SignGold);
            var name = Board(NameBoardWidthMetres, NameBoardHeightMetres, Surface.SignCream);
            return new InnSite(Name, new GroundRing(corners), look, hasYard, picture, name);
        }

        private static PaintedBoard Board(double widthMetres, double heightMetres, Surface paint)
        {
            var patch = new PaintedPatch(paint, FirstCoat, OneTriangle);
            return new PaintedBoard(widthMetres, heightMetres, new List<PaintedPatch> { patch });
        }
    }
}
