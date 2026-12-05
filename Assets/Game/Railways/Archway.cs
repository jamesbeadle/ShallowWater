using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public readonly struct Archway
    {
        private const double Square = 0;

        public Archway(Span reach, double skew, bool isAGirderSpan)
        {
            Reach = reach;
            Skew = skew;
            IsAGirderSpan = isAGirderSpan;
        }

        public Span Reach { get; }
        public double Skew { get; }
        public bool IsAGirderSpan { get; }
        public double Middle => Reach.Middle;
        public ArcadeEdge From => new ArcadeEdge(Reach.From, Skew);
        public ArcadeEdge To => new ArcadeEdge(Reach.To, Skew);

        public static Archway Over(Crossing crossing)
        {
            return new Archway(crossing.Reach, crossing.Skew, !crossing.IsARoad);
        }

        public static Archway SquareAcross(Span reach)
        {
            return new Archway(reach, Square, false);
        }
    }
}
