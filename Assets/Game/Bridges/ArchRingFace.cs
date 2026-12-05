using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class ArchRingFace
    {
        private const double AtTheSoffit = 0;

        public static void Turn(SurfaceShapes surfaces, BridgeWall wall)
        {
            var ring = new Shape();
            var soffit = ArchCurve.Soffit;
            var extrados = ArchCurve.Extrados;
            for (var segment = 0; segment + 1 < soffit.Count; segment++)
            {
                var corners = new[] { wall.Outside(soffit[segment]), wall.Outside(soffit[segment + 1]), wall.Outside(extrados[segment + 1]), wall.Outside(extrados[segment]) };
                var places = new[] { Inner(soffit[segment]), Inner(soffit[segment + 1]), Outer(soffit[segment + 1]), Outer(soffit[segment]) };
                Facet.Add(ring, corners, places, wall.SeenFromTheCanal(soffit[segment].FromTheCrownMetres));
            }
            surfaces.Add(wall.Ring, ring);
        }

        private static SurfacePlace Inner(ArchPoint point)
        {
            return new SurfacePlace(point.AlongTheArcMetres, AtTheSoffit);
        }

        private static SurfacePlace Outer(ArchPoint point)
        {
            return new SurfacePlace(point.AlongTheArcMetres, BridgeForm.RingDepthMetres);
        }
    }
}
