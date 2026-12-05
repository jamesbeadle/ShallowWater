using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class WallFaces
    {
        private const double BelowTheRoadMetres = 0.1;

        public static void Raise(SurfaceShapes surfaces, BridgeWall wall)
        {
            var bricks = new Shape();
            Spandrel(bricks, wall);
            foreach (var end in WallStations.Ends) BesideTheArch(bricks, wall, end);
            FacingTheRoad(bricks, wall);
            surfaces.Add(wall.Bricks, bricks);
        }

        private static void Spandrel(Shape bricks, BridgeWall wall)
        {
            var extrados = ArchCurve.Extrados;
            for (var segment = 0; segment + 1 < extrados.Count; segment++)
            {
                var from = extrados[segment];
                var to = extrados[segment + 1];
                var top = new[] { TopOutside(wall, to.FromTheCrownMetres), TopOutside(wall, from.FromTheCrownMetres) };
                var corners = new[] { wall.Outside(from), wall.Outside(to), top[0], top[1] };
                Facet.Add(bricks, corners, wall.SeenFromTheCanal(from.FromTheCrownMetres));
            }
        }

        private static void BesideTheArch(Shape bricks, BridgeWall wall, double end)
        {
            Haunch(bricks, wall, end);
            var stations = WallStations.BesideTheArch(end);
            for (var station = 0; station + 1 < stations.Count; station++) Panel(bricks, wall, stations[station], stations[station + 1]);
        }

        private static void Haunch(Shape bricks, BridgeWall wall, double end)
        {
            var springing = end * BridgeForm.HalfSpanMetres;
            var ringEnd = end < 0 ? ArchCurve.Extrados[0] : ArchCurve.Extrados[ArchCurve.Segments];
            var corners = new[]
            {
                wall.Outside(springing, BridgeForm.FootMetres), wall.Outside(ringEnd.FromTheCrownMetres, BridgeForm.FootMetres),
                wall.Outside(ringEnd), wall.Outside(springing, BridgeForm.SpringingMetres),
            };
            Facet.Add(bricks, corners, wall.SeenFromTheCanal(springing));
        }

        private static void Panel(Shape bricks, BridgeWall wall, double from, double to)
        {
            var foot = BridgeForm.FootMetres;
            var corners = new[] { wall.Outside(from, foot), wall.Outside(to, foot), TopOutside(wall, to), TopOutside(wall, from) };
            Facet.Add(bricks, corners, wall.SeenFromTheCanal(from));
        }

        private static void FacingTheRoad(Shape bricks, BridgeWall wall)
        {
            var stations = WallStations.All;
            for (var station = 0; station + 1 < stations.Count; station++)
            {
                var from = stations[station];
                var to = stations[station + 1];
                var corners = new[] { FootInside(wall, from), FootInside(wall, to), TopInside(wall, to), TopInside(wall, from) };
                Facet.Add(bricks, corners, wall.SeenFromTheRoad(from));
            }
        }

        private static WorldPoint TopOutside(BridgeWall wall, double fromTheCrownMetres)
        {
            return wall.Outside(fromTheCrownMetres, wall.TopAt(fromTheCrownMetres));
        }

        private static WorldPoint TopInside(BridgeWall wall, double fromTheCrownMetres)
        {
            return wall.At(fromTheCrownMetres, BridgeWall.InnerFace, wall.TopAt(fromTheCrownMetres));
        }

        private static WorldPoint FootInside(BridgeWall wall, double fromTheCrownMetres)
        {
            return wall.At(fromTheCrownMetres, BridgeWall.InnerFace, wall.DeckAt(fromTheCrownMetres) - BelowTheRoadMetres);
        }
    }
}
