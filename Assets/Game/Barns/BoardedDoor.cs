using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class BoardedDoor
    {
        private const double SetBackMetres = 0.1;
        private const double LedgeProudMetres = 0.035;
        private const double LedgeHalfDepthMetres = 0.075;
        private const double LedgeInFromTheEdgeMetres = 0.05;
        private const double MeetingStileHalfWidthMetres = 0.05;
        private const double FlushWithTheBoards = 0;
        private static readonly double[] LedgeSharesOfTheHeight = { 0.1, 0.5, 0.9 };

        public static void Hang(SurfaceShapes surfaces, Surface walls, WallFace face, Opening doorway)
        {
            surfaces.Add(walls, Recess.Reveals(face, doorway, SetBackMetres));
            surfaces.Add(Surface.Timber, Recess.Filling(face, doorway, SetBackMetres, Fitting.None));
            var boards = face.Inset(SetBackMetres);
            foreach (var share in LedgeSharesOfTheHeight) Ledge(surfaces, boards, doorway, share);
        }

        public static void HangAPair(SurfaceShapes surfaces, Surface walls, WallFace face, Opening doorway)
        {
            Hang(surfaces, walls, face, doorway);
            var boards = face.Inset(SetBackMetres);
            var rise = boards.Rise;
            var middle = doorway.CentreAlong;
            var stile = boards.Slab(middle - MeetingStileHalfWidthMetres, middle + MeetingStileHalfWidthMetres, FlushWithTheBoards, LedgeProudMetres);
            surfaces.AddBlock(Surface.Timber, stile, rise.FootMetres + doorway.Bottom, rise.FootMetres + doorway.Top);
        }

        private static void Ledge(SurfaceShapes surfaces, WallFace boards, Opening doorway, double shareOfTheHeight)
        {
            var rise = boards.Rise;
            var height = rise.FootMetres + doorway.Bottom + doorway.HeightMetres * shareOfTheHeight;
            var from = doorway.Left + LedgeInFromTheEdgeMetres;
            var to = doorway.Right - LedgeInFromTheEdgeMetres;
            var ledge = boards.Slab(from, to, FlushWithTheBoards, LedgeProudMetres);
            surfaces.AddBlock(Surface.Timber, ledge, height - LedgeHalfDepthMetres, height + LedgeHalfDepthMetres);
        }
    }
}
