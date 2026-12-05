using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class EndPiers
    {
        private const double HalfWidthMetres = 0.28;
        private const double AboveTheWallMetres = 0.14;
        private const double CapOverhangMetres = 0.04;
        private const double CapDepthMetres = 0.09;
        private const double Half = 0.5;

        public static void Stand(SurfaceShapes surfaces, BridgeSite site, BridgeFrame frame, BridgeWall wall)
        {
            foreach (var end in WallStations.Ends)
            {
                var fromTheCrown = end * BridgeForm.PiersStandMetres;
                var top = wall.TopAt(fromTheCrown) + AboveTheWallMetres;
                surfaces.AddSolid(site.Walls, Footprint(site, frame, wall.Face, end, HalfWidthMetres), BridgeForm.FootMetres, top);
                surfaces.AddBlock(Surface.Coping, Footprint(site, frame, wall.Face, end, HalfWidthMetres + CapOverhangMetres), top, top + CapDepthMetres);
            }
        }

        public static GroundRing Footprint(BridgeSite site, BridgeFrame frame, double face, double end, double halfWidthMetres)
        {
            var fromTheRoad = site.DeckHalfWidthMetres + BridgeForm.WingSplayMetres + BridgeForm.WallThicknessMetres * Half;
            var downstream = face * fromTheRoad;
            var across = BridgeForm.CrownAcrossMetres + end * (BridgeForm.PiersStandMetres + HalfWidthMetres);
            return new GroundRing(new[]
            {
                frame.On(downstream - halfWidthMetres, across - halfWidthMetres), frame.On(downstream + halfWidthMetres, across - halfWidthMetres),
                frame.On(downstream + halfWidthMetres, across + halfWidthMetres), frame.On(downstream - halfWidthMetres, across + halfWidthMetres),
            });
        }
    }
}
