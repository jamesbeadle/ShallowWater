using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public static class Viaduct
    {
        private const double ArchSpanMetres = 9.14;
        private const double PierMetres = 1.83;
        private const double Square = 0;

        public static Arcade Spanning(Span reach, IEnumerable<Crossing> roadsBeneath)
        {
            var archways = new List<Archway>();
            var standsFrom = reach.From;
            foreach (var road in roadsBeneath.Select(Archway.Over))
            {
                var wedge = Math.Abs(road.Skew) * Arcade.HalfWidthMetres;
                var roadReach = road.Reach;
                archways.AddRange(SquareArches(new Span(standsFrom, roadReach.From - wedge)));
                archways.Add(road);
                standsFrom = roadReach.To + wedge;
            }
            archways.AddRange(SquareArches(new Span(standsFrom, reach.To)));
            var end = Math.Max(reach.To, standsFrom + PierMetres);
            return new Arcade(new ArcadeEdge(reach.From, Square), archways, new ArcadeEdge(end, Square));
        }

        private static IEnumerable<Archway> SquareArches(Span gap)
        {
            var pitch = ArchSpanMetres + PierMetres;
            var count = (int)Math.Round((gap.Length - PierMetres) / pitch);
            if (count < 1) yield break;
            var span = (gap.Length - (count + 1) * PierMetres) / count;
            for (var arch = 0; arch < count; arch++)
            {
                var from = gap.From + PierMetres + arch * (span + PierMetres);
                yield return Archway.SquareAcross(new Span(from, from + span));
            }
        }
    }
}
