using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class NeckEnds
    {
        private const double BeyondTheEndMetres = 1;
        private const double SeenFromMetres = 30;
        private const double Offside = -PoundLimits.TowpathSide;
        private const double MidChannel = 0;
        private const double Upstream = -1;
        private const double Downstream = 1;

        public static void Close(SurfaceShapes surfaces, BridgeNeck neck, IReadOnlyList<Stretch> stretches)
        {
            Close(surfaces, neck, stretches, neck.Reach.From, Upstream);
            Close(surfaces, neck, stretches, neck.Reach.To, Downstream);
        }

        private static void Close(SurfaceShapes surfaces, BridgeNeck neck, IReadOnlyList<Stretch> stretches, double end, double onwards)
        {
            var neighbour = stretches.FirstOrDefault(stretch => stretch.IsAround(end + onwards * BeyondTheEndMetres));
            var seenFrom = neck.At(end + onwards * SeenFromMetres, new Kerb(MidChannel, Heights.BankTopMetres));
            var stone = new Shape();
            Facet.Add(stone, Quoin(neck, end, Offside), seenFrom);
            if (!neighbour.HasHardEdge) Facet.Add(stone, Quoin(neck, end, PoundLimits.TowpathSide), seenFrom);
            surfaces.Add(Surface.Coping, stone);
        }

        private static IReadOnlyList<WorldPoint> Quoin(BridgeNeck neck, double end, double side)
        {
            var edge = side * PoundLimits.ChannelHalfWidthMetres;
            var softEdgeEnds = side * (PoundLimits.ChannelHalfWidthMetres + CanalSection.SoftEdgeWidthMetres);
            return new[]
            {
                neck.At(end, new Kerb(edge, Heights.WaterMetres)), neck.At(end, new Kerb(edge, Heights.BankTopMetres)),
                neck.At(end, new Kerb(softEdgeEnds, Heights.BankTopMetres)),
            };
        }
    }
}
