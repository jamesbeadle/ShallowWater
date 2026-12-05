using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public static class InnSign
    {
        private const double PostOutFromTheWallMetres = 0.9;
        private const double PostInFromTheCornerMetres = 0.7;
        private const double PostSideMetres = 0.18;
        private const double PostHeightMetres = 4.5;
        private const double ArmBeyondTheBoardMetres = 0.3;
        private const double ArmDepthMetres = 0.12;
        private const double ArmHeightMetres = 4.1;
        private const double BoardThicknessMetres = 0.06;
        private const double BoardTopMetres = 3.85;
        private const double HangerSideMetres = 0.025;
        private const double HangerInsetMetres = 0.12;
        private const double Half = 0.5;

        public static void Hang(SurfaceShapes surfaces, Plot inn, PaintedBoard painting)
        {
            var outwards = inn.Backwards * -1;
            var foot = inn.At(PostInFromTheCornerMetres, -PostOutFromTheWallMetres);
            var width = painting.WidthMetres;
            var armReach = width + ArmBeyondTheBoardMetres;
            Box(surfaces, Surface.Timber, foot, outwards, PostSideMetres, PostSideMetres, new Rise(0, PostHeightMetres));
            Box(surfaces, Surface.Timber, foot + outwards * (armReach * Half), outwards, armReach, ArmDepthMetres, new Rise(ArmHeightMetres - ArmDepthMetres, ArmHeightMetres));
            var nearEdge = foot + outwards * PostSideMetres;
            var farEdge = nearEdge + outwards * width;
            var hung = new Rise(BoardTopMetres - painting.HeightMetres, BoardTopMetres);
            Box(surfaces, Surface.SignBoard, nearEdge + outwards * (width * Half), outwards, width, BoardThicknessMetres, hung);
            Hangers(surfaces, nearEdge, outwards, width);
            var faces = new Rise(Heights.GroundMetres + hung.FootMetres, Heights.GroundMetres + hung.TopMetres);
            BoardPainting.Paint(surfaces, Face(nearEdge, farEdge, faces), painting);
            BoardPainting.Paint(surfaces, Face(farEdge, nearEdge, faces), painting);
        }

        private static WallFace Face(GroundPoint from, GroundPoint to, Rise rise)
        {
            var edgeOn = new WallFace(from, to, rise);
            return edgeOn.Inset(-BoardThicknessMetres * Half);
        }

        private static void Hangers(SurfaceShapes surfaces, GroundPoint nearEdge, GroundPoint outwards, double widthMetres)
        {
            var hanging = new Rise(BoardTopMetres, ArmHeightMetres - ArmDepthMetres);
            foreach (var along in new[] { HangerInsetMetres, widthMetres - HangerInsetMetres })
            {
                Box(surfaces, Surface.Iron, nearEdge + outwards * along, outwards, HangerSideMetres, HangerSideMetres, hanging);
            }
        }

        private static void Box(SurfaceShapes surfaces, Surface surface, GroundPoint centre, GroundPoint along, double lengthMetres, double widthMetres, Rise aboveTheGround)
        {
            var footprint = Footprints.Oblong(centre, along, lengthMetres * Half, widthMetres * Half);
            surfaces.AddBlock(surface, footprint, Heights.GroundMetres + aboveTheGround.FootMetres, Heights.GroundMetres + aboveTheGround.TopMetres);
        }
    }
}
