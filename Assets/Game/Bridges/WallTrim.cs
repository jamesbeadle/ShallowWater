using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class WallTrim
    {
        private const double CopingOverhangMetres = 0.035;
        private const double CopingDepthMetres = 0.09;
        private const double StringCourseProudMetres = 0.03;
        private const double StringCourseDepthMetres = 0.075;
        private const double StringCourseBelowTheRoadMetres = 0.02;

        public static void Lay(SurfaceShapes surfaces, BridgeWall wall)
        {
            var coping = new Shape();
            var stringCourse = new Shape();
            var stations = WallStations.All;
            for (var station = 0; station + 1 < stations.Count; station++)
            {
                Coping(coping, wall, stations[station], stations[station + 1]);
                StringCourse(stringCourse, wall, stations[station], stations[station + 1]);
            }
            surfaces.Add(Surface.Coping, coping);
            surfaces.Add(wall.Bricks, stringCourse);
        }

        private static void Coping(Shape coping, BridgeWall wall, double from, double to)
        {
            var inner = new WallEdge(BridgeWall.InnerFace - CopingOverhangMetres, wall.TopAt);
            var outer = new WallEdge(BridgeWall.OuterFace + CopingOverhangMetres, wall.TopAt);
            var cell = new WallCell(wall, from, to);
            cell.Face(coping, inner.Raised(CopingDepthMetres), outer.Raised(CopingDepthMetres), wall.SeenFromAbove(from));
            cell.Face(coping, outer, outer.Raised(CopingDepthMetres), wall.SeenFromTheCanal(from));
            cell.Face(coping, inner, inner.Raised(CopingDepthMetres), wall.SeenFromTheRoad(from));
        }

        private static void StringCourse(Shape bricks, BridgeWall wall, double from, double to)
        {
            var onTheWall = new WallEdge(BridgeWall.OuterFace, wall.DeckAt).Raised(-StringCourseBelowTheRoadMetres);
            var proud = new WallEdge(BridgeWall.OuterFace + StringCourseProudMetres, wall.DeckAt).Raised(-StringCourseBelowTheRoadMetres);
            var cell = new WallCell(wall, from, to);
            cell.Face(bricks, onTheWall.Raised(StringCourseDepthMetres), proud.Raised(StringCourseDepthMetres), wall.SeenFromAbove(from));
            cell.Face(bricks, proud, proud.Raised(StringCourseDepthMetres), wall.SeenFromTheCanal(from));
            cell.Face(bricks, onTheWall, proud, wall.SeenFromBelow(from));
        }
    }
}
