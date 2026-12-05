using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class TimberFrame
    {
        private const double PlinthMetres = 0.6;
        private const double AboutAPanelMetres = 1.4;
        private const double TimberHalfWidthMetres = 0.09;
        private const double ProudMetres = 0.03;
        private const double FlushWithTheWall = 0;
        private const double KingPostBelowTheRidgeMetres = 0.25;
        private const double Half = 0.5;
        private const int FewestPanels = 1;
        private static readonly double[] RailSharesOfTheHeight = { 0, 0.5, 1 };

        public static void Clad(SurfaceShapes surfaces, WallFace face, Opening doorway)
        {
            Frame(surfaces, face.Between(0, doorway.Left));
            Frame(surfaces, face.Between(doorway.Right, face.LengthMetres));
            var overTheDoor = face.Between(doorway.Left, doorway.Right);
            Rail(surfaces, overTheDoor, doorway.Top + TimberHalfWidthMetres);
            Rail(surfaces, overTheDoor, face.HeightMetres - TimberHalfWidthMetres);
        }

        public static void CladAnEnd(SurfaceShapes surfaces, WallFace end, double ridgeMetres)
        {
            Frame(surfaces, end);
            var rise = end.Rise;
            var middle = end.LengthMetres * Half;
            var kingPost = end.Slab(middle - TimberHalfWidthMetres, middle + TimberHalfWidthMetres, FlushWithTheWall, ProudMetres);
            surfaces.AddBlock(Surface.Timber, kingPost, rise.TopMetres, ridgeMetres - KingPostBelowTheRidgeMetres);
        }

        private static void Frame(SurfaceShapes surfaces, WallFace panel)
        {
            var panels = Math.Max(FewestPanels, (int)Math.Round(panel.LengthMetres / AboutAPanelMetres));
            var spacing = (panel.LengthMetres - 2 * TimberHalfWidthMetres) / panels;
            for (var post = 0; post <= panels; post++) Post(surfaces, panel, TimberHalfWidthMetres + post * spacing);
            var framed = panel.HeightMetres - PlinthMetres - 2 * TimberHalfWidthMetres;
            foreach (var share in RailSharesOfTheHeight) Rail(surfaces, panel, PlinthMetres + TimberHalfWidthMetres + framed * share);
        }

        private static void Post(SurfaceShapes surfaces, WallFace panel, double along)
        {
            var rise = panel.Rise;
            var post = panel.Slab(along - TimberHalfWidthMetres, along + TimberHalfWidthMetres, FlushWithTheWall, ProudMetres);
            surfaces.AddBlock(Surface.Timber, post, rise.FootMetres + PlinthMetres, rise.TopMetres);
        }

        private static void Rail(SurfaceShapes surfaces, WallFace panel, double height)
        {
            var rise = panel.Rise;
            var middle = rise.FootMetres + height;
            var rail = panel.Slab(0, panel.LengthMetres, FlushWithTheWall, ProudMetres);
            surfaces.AddBlock(Surface.Timber, rail, middle - TimberHalfWidthMetres, middle + TimberHalfWidthMetres);
        }
    }
}
