using System.Collections.Generic;

namespace ShallowWater.Game.Railways
{
    public readonly struct Stretch
    {
        public Stretch(ArcadeEdge from, ArcadeEdge to)
        {
            From = from;
            To = to;
        }

        public ArcadeEdge From { get; }
        public ArcadeEdge To { get; }
        public double StartsAlong => From.Along;
        public double EndsAlong => To.Along;
        public bool HasLength => EndsAlong > StartsAlong;

        public IEnumerable<ArcadeEdge> Stations(IReadOnlyList<double> alongs)
        {
            yield return From;
            foreach (var along in alongs)
            {
                var isInside = along > StartsAlong && along < EndsAlong;
                if (isInside) yield return new ArcadeEdge(along, 0);
            }
            yield return To;
        }
    }
}
