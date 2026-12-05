using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class Parapets
    {
        public const double HeightMetres = 1.55;
        public const double CopingDepthMetres = 0.12;
        private const double Half = 0.5;
        private const double CentreMetres = 4.575;
        private const double ReturnMetres = 2;
        private const double LongestPieceMetres = 5;
        private const double StringCourseBelowMetres = 0.1;
        private const double StringCourseProudMetres = 0.04;
        private static readonly Scantling Wall = new Scantling(0.35, HeightMetres);
        private static readonly Scantling Coping = new Scantling(0.47, CopingDepthMetres);
        private static readonly Scantling StringCourse = new Scantling(0.12, 0.2);

        public static void Raise(SurfaceShapes surfaces, Railway railway, Arcade arcade, double side)
        {
            var across = side * CentreMetres;
            var from = arcade.From;
            var to = arcade.To;
            var run = new Span(from.AlongAt(across) - ReturnMetres, to.AlongAt(across) + ReturnMetres);
            var face = side * (Arcade.HalfWidthMetres + StringCourseProudMetres);
            foreach (var piece in run.Pieces(LongestPieceMetres))
            {
                surfaces.Add(Surface.Brickwork, Course(railway, piece, across, HeightMetres * Half, Wall));
                surfaces.Add(Surface.Dressing, Course(railway, piece, across, HeightMetres + CopingDepthMetres * Half, Coping));
                surfaces.Add(Surface.Dressing, Course(railway, piece, face, -StringCourseBelowMetres, StringCourse));
            }
        }

        private static Shape Course(Railway railway, Span piece, double across, double aboveTheCess, Scantling section)
        {
            var from = new TrackPoint(piece.From, across, railway.CessMetresAt(piece.From) + aboveTheCess);
            var to = new TrackPoint(piece.To, across, railway.CessMetresAt(piece.To) + aboveTheCess);
            return Masonry.Course(railway, from, to, section);
        }
    }
}
