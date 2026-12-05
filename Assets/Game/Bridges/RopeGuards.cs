using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class RopeGuards
    {
        private const double RadiusMetres = 0.035;
        private const double TopAboveThePathMetres = 1.45;
        private const int Sides = 8;

        public static void Fix(SurfaceShapes surfaces, BridgeSite site, BridgeFrame frame)
        {
            foreach (var face in BridgeWall.Faces)
            {
                var corner = face * site.BarrelHalfLengthMetres;
                var foot = frame.At(corner, BridgeForm.TowpathWallAcrossMetres, Heights.BankTopMetres);
                var top = frame.At(corner, BridgeForm.TowpathWallAcrossMetres, Heights.BankTopMetres + TopAboveThePathMetres);
                surfaces.Add(Surface.Iron, Tube.Along(new[] { foot, top }, RadiusMetres, Sides));
            }
        }
    }
}
