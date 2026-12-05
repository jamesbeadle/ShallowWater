using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Barns
{
    public static class DutchBarn
    {
        public const double BayMetres = 4.57;
        public const double SpanMetres = 7.3;
        public const double EavesAboveTheGroundMetres = 4.9;
        public const int Bays = 4;
        public const double LengthMetres = Bays * BayMetres;
        private const double StanchionHalfSideMetres = 0.06;
        private const double EavesRailHalfDepthMetres = 0.07;
        private const double RibBelowTheSheetsMetres = 0.05;
        private const double RibRadiusMetres = 0.035;
        private const double TieRodRadiusMetres = 0.012;
        private const int RodSides = 5;
        private const double HayInFromTheStanchionsMetres = 0.45;
        private const double HayBelowTheEavesMetres = 0.7;
        private const int BaysOfHay = Bays - 1;
        private const double Half = 0.5;
        private static readonly double[] Sides = { 0, SpanMetres };

        public static void Raise(SurfaceShapes surfaces, Plot plot)
        {
            var eaves = Heights.GroundMetres + EavesAboveTheGroundMetres;
            var roof = new DutchBarnRoof(plot, eaves);
            roof.Lay(surfaces);
            for (var frame = 0; frame <= Bays; frame++) RaiseAFrame(surfaces, plot, roof, frame * BayMetres);
            foreach (var side in Sides)
            {
                var rail = plot.Oblong(LengthMetres * Half, side, LengthMetres * Half, StanchionHalfSideMetres);
                surfaces.AddBlock(Surface.Iron, rail, eaves - 2 * EavesRailHalfDepthMetres, eaves);
            }
            StackTheHay(surfaces, plot);
        }

        public static IEnumerable<GroundRing> Footings(Plot plot)
        {
            yield return plot.Oblong(LengthMetres * Half, SpanMetres * Half, LengthMetres * Half, SpanMetres * Half);
        }

        private static void RaiseAFrame(SurfaceShapes surfaces, Plot plot, DutchBarnRoof roof, double along)
        {
            var eaves = Heights.GroundMetres + EavesAboveTheGroundMetres;
            foreach (var side in Sides)
            {
                var stanchion = plot.Oblong(along, side, StanchionHalfSideMetres, StanchionHalfSideMetres);
                surfaces.AddSolid(Surface.Iron, stanchion, Heights.GroundMetres, eaves);
            }
            surfaces.Add(Surface.Iron, Tube.Along(roof.Arch(along, RibBelowTheSheetsMetres), RibRadiusMetres, RodSides));
            var tieRod = new[] { plot.Point(along, 0, eaves), plot.Point(along, SpanMetres, eaves) };
            surfaces.Add(Surface.Iron, Tube.Along(tieRod, TieRodRadiusMetres, RodSides));
        }

        private static void StackTheHay(SurfaceShapes surfaces, Plot plot)
        {
            var halfLength = BaysOfHay * BayMetres * Half - HayInFromTheStanchionsMetres;
            var halfWidth = SpanMetres * Half - HayInFromTheStanchionsMetres;
            var stack = plot.Oblong(BaysOfHay * BayMetres * Half, SpanMetres * Half, halfLength, halfWidth);
            var top = Heights.GroundMetres + EavesAboveTheGroundMetres - HayBelowTheEavesMetres;
            surfaces.AddSolid(Surface.Straw, stack, Heights.GroundMetres, top);
        }
    }
}
