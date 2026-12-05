using System.Collections.Generic;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Trapped
{
    public static class BreastLines
    {
        private const double Half = 0.5;
        private const double SagMetres = 0.03;

        public static Shape AtTheBow(MooredBoat outside)
        {
            var inside = outside.MadeFastTo;
            return HauledTight(BoatLineEnds.Bow(outside.Hull), BoatLineEnds.Bow(inside.Hull));
        }

        public static Shape AtTheStern(MooredBoat outside)
        {
            var inside = outside.MadeFastTo;
            var hers = outside.Hull;
            var theirs = inside.Hull;
            var onHer = BoatLineEnds.Stern(hers, outside.Form, theirs.Position);
            return HauledTight(onHer, BoatLineEnds.Stern(theirs, inside.Form, hers.Position));
        }

        private static Shape HauledTight(LineEnd from, LineEnd to)
        {
            var start = from.Tie;
            var end = to.Tie;
            var belly = new WorldPoint((start.East + end.East) * Half, (start.Height + end.Height) * Half - SagMetres, (start.North + end.North) * Half);
            return Rope.Laid(new List<WorldPoint> { start, belly, end });
        }
    }
}
