using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class ArchBarrel
    {
        public static void Turn(SurfaceShapes surfaces, BridgeSite site, BridgeFrame frame)
        {
            var reach = site.BarrelHalfLengthMetres;
            var onTheWater = frame.At(0, BridgeForm.CrownAcrossMetres, Heights.WaterMetres);
            var rows = new List<IReadOnlyList<WorldPoint>>();
            var places = new List<IReadOnlyList<SurfacePlace>>();
            foreach (var point in ArchCurve.Soffit)
            {
                rows.Add(new[] { frame.At(-reach, point), frame.At(reach, point) });
                places.Add(new[] { new SurfacePlace(0, point.AlongTheArcMetres), new SurfacePlace(reach + reach, point.AlongTheArcMetres) });
            }
            surfaces.Add(Surface.ArchSoffit, Loft.Over(rows, places, onTheWater));
            var abutments = new Shape();
            Abutment(abutments, frame, reach, BridgeForm.TowpathWallAcrossMetres, onTheWater);
            Abutment(abutments, frame, reach, BridgeForm.OffsideWallAcrossMetres, onTheWater);
            surfaces.Add(site.Walls, abutments);
        }

        private static void Abutment(Shape bricks, BridgeFrame frame, double reach, double across, WorldPoint onTheWater)
        {
            var corners = new[]
            {
                frame.At(-reach, across, Heights.BankTopMetres), frame.At(reach, across, Heights.BankTopMetres),
                frame.At(reach, across, BridgeForm.SpringingMetres), frame.At(-reach, across, BridgeForm.SpringingMetres),
            };
            Facet.Add(bricks, corners, onTheWater);
        }
    }
}
