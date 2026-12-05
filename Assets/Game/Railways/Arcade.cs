using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public sealed class Arcade
    {
        public const double HalfWidthMetres = 4.75;
        public const double AbutmentMetres = 1.5;

        public Arcade(ArcadeEdge from, IEnumerable<Archway> archways, ArcadeEdge to)
        {
            From = from;
            Archways = archways.ToList();
            To = to;
        }

        public ArcadeEdge From { get; }
        public ArcadeEdge To { get; }
        public IReadOnlyList<Archway> Archways { get; }
        public double StartsAlong => From.Along;
        public double EndsAlong => To.Along;
        public int ArchCount => Archways.Count;
        public Span Reach => new Span(StartsAlong, EndsAlong);

        public IEnumerable<Stretch> Piers
        {
            get
            {
                var standsFrom = From;
                foreach (var archway in Archways)
                {
                    yield return new Stretch(standsFrom, archway.From);
                    standsFrom = archway.To;
                }
                yield return new Stretch(standsFrom, To);
            }
        }

        public static Arcade Bridging(Crossing crossing)
        {
            var archway = Archway.Over(crossing);
            var reach = archway.Reach;
            var from = new ArcadeEdge(reach.From - AbutmentMetres, crossing.Skew);
            var to = new ArcadeEdge(reach.To + AbutmentMetres, crossing.Skew);
            return new Arcade(from, new[] { archway }, to);
        }
    }
}
