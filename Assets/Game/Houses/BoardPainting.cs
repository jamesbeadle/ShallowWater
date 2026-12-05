using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public static class BoardPainting
    {
        private const double CoatMetres = 0.004;
        private const int CornersOfATriangle = 3;
        private const int CoordinatesOfACorner = 2;
        private const int CoordinatesOfATriangle = CornersOfATriangle * CoordinatesOfACorner;
        private const int FirstCoatAboveTheBoard = 1;

        public static void Paint(SurfaceShapes surfaces, WallFace board, PaintedBoard painting)
        {
            foreach (var patch in painting.Patches) surfaces.Add(patch.Paint, Laid(board, patch));
        }

        private static Shape Laid(WallFace board, PaintedPatch patch)
        {
            var coatsAboveTheBoard = patch.Coat + FirstCoatAboveTheBoard;
            var coat = board.Inset(-coatsAboveTheBoard * CoatMetres);
            var triangles = patch.Triangles;
            var width = board.LengthMetres;
            var laid = new Shape();
            for (var first = 0; first + CoordinatesOfATriangle <= triangles.Count; first += CoordinatesOfATriangle)
            {
                var corners = new WorldPoint[CornersOfATriangle];
                for (var corner = 0; corner < CornersOfATriangle; corner++)
                {
                    var across = width - triangles[first + corner * CoordinatesOfACorner];
                    var up = triangles[first + corner * CoordinatesOfACorner + 1];
                    corners[corner] = coat.Point(across, up);
                }
                Facet.Add(laid, corners, coat.SeenFrom(width - triangles[first], triangles[first + 1]));
            }
            return laid;
        }
    }
}
