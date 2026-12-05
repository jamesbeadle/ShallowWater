using System;
using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Ground
{
    public readonly struct Span
    {
        private const double Half = 0.5;

        public Span(double from, double to)
        {
            From = from;
            To = to;
        }

        public static Span Around(double middle, double reach)
        {
            return new Span(middle - reach, middle + reach);
        }

        public double From { get; }
        public double To { get; }
        public double Length => To - From;
        public double Middle => From + Length * Half;

        public bool IsAround(double along)
        {
            return along >= From && along <= To;
        }

        public IReadOnlyList<Span> Outside(IEnumerable<Span> taken)
        {
            var left = new List<Span>();
            var from = From;
            foreach (var gap in taken.OrderBy(gap => gap.From))
            {
                if (gap.From > from) left.Add(new Span(from, Math.Min(gap.From, To)));
                from = Math.Max(from, gap.To);
            }
            if (from < To) left.Add(new Span(from, To));
            return left;
        }

        public IEnumerable<Span> Pieces(double longestMetres)
        {
            var count = Math.Max(1, (int)Math.Ceiling(Length / longestMetres));
            var pieceLength = Length / count;
            for (var piece = 0; piece < count; piece++) yield return new Span(From + pieceLength * piece, From + pieceLength * (piece + 1));
        }
    }
}
