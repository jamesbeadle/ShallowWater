using ShallowWater.Game.Boat;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Trapped
{
    public static class CabinLettering
    {
        private const double CoatMetres = 0.004;
        private const int FirstCoatAboveThePaintwork = 1;
        private const int CornersOfATriangle = 3;
        private const int CoordinatesOfACorner = 2;
        private const int CoordinatesOfATriangle = CornersOfATriangle * CoordinatesOfACorner;
        private const double PanelBackAlong = SparrowForm.CabinBackAlong + SparrowForm.PanelInsetMetres;
        private const double PanelFrontAlong = SparrowForm.EngineRoomAlong - SparrowForm.PanelInsetMetres;
        private const double LeanInPerMetre = (SparrowForm.CabinFootHalfWidthMetres - SparrowForm.CabinTopHalfWidthMetres) / (SparrowForm.CabinSideTopMetres - SparrowForm.CabinFootMetres);
        private static readonly double[] Sides = { BoatSides.Port, BoatSides.Starboard };

        public static SurfaceShapes On(PaintedBoard lettering)
        {
            var surfaces = new SurfaceShapes();
            foreach (var patch in lettering.Patches)
            {
                foreach (var side in Sides) surfaces.Add(patch.Paint, Laid(patch, side));
            }
            return surfaces;
        }

        private static Shape Laid(PaintedPatch patch, double side)
        {
            var laid = new Shape();
            var triangles = patch.Triangles;
            for (var first = 0; first + CoordinatesOfATriangle <= triangles.Count; first += CoordinatesOfATriangle)
            {
                var corners = new WorldPoint[CornersOfATriangle];
                for (var corner = 0; corner < CornersOfATriangle; corner++) corners[corner] = OnTheCabinSide(patch, first + corner * CoordinatesOfACorner, side);
                var middle = corners[0];
                Facet.Add(laid, corners, new WorldPoint(side * BoatSize.BeamMetres, middle.Height, middle.North));
            }
            return laid;
        }

        private static WorldPoint OnTheCabinSide(PaintedPatch patch, int coordinate, double side)
        {
            var triangles = patch.Triangles;
            var fromTheLeft = triangles[coordinate];
            var height = SparrowForm.PanelFootMetres + triangles[coordinate + 1];
            var isToStarboard = side == BoatSides.Starboard;
            var along = isToStarboard ? PanelBackAlong + fromTheLeft : PanelFrontAlong - fromTheLeft;
            var paintwork = SparrowForm.CabinFootHalfWidthMetres - LeanInPerMetre * (height - SparrowForm.CabinFootMetres);
            var coats = patch.Coat + FirstCoatAboveThePaintwork;
            return new WorldPoint(side * (paintwork + coats * CoatMetres), height, along);
        }
    }
}
