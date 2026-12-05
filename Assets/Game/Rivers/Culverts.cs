using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public static class Culverts
    {
        private const double HeadwallBeyondTheCoveringMetres = 0.5;
        private const double MostSkewedSine = 0.5;

        public static List<Span> Under(Reach reach, IReadOnlyList<Covering> coverings)
        {
            var water = reach.Water;
            var covered = coverings.SelectMany(covering => Under(water.Line, covering));
            return Merged(covered.OrderBy(span => span.From));
        }

        private static IEnumerable<Span> Under(GroundLine brook, Covering covering)
        {
            foreach (var crossing in LineCrossings.Of(brook, covering.Line))
            {
                var acrossTheCovering = covering.HalfWidthMetres / Math.Max(crossing.Sine, MostSkewedSine);
                yield return Span.Around(crossing.Along, acrossTheCovering + HeadwallBeyondTheCoveringMetres);
            }
        }

        private static List<Span> Merged(IEnumerable<Span> inOrder)
        {
            var merged = new List<Span>();
            foreach (var span in inOrder)
            {
                var last = merged.Count - 1;
                var isRunningOn = last >= 0 && span.From <= merged[last].To;
                if (!isRunningOn)
                {
                    merged.Add(span);
                    continue;
                }
                var before = merged[last];
                var reachesTo = Math.Max(before.To, span.To);
                merged[last] = new Span(before.From, reachesTo);
            }
            return merged;
        }
    }
}
