using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Pound
{
    public readonly struct CutFrame
    {
        private const double OnTheCentreLine = 0;

        private readonly GroundPoint origin;

        private CutFrame(GroundPoint origin, GroundPoint ahead)
        {
            this.origin = origin;
            Ahead = ahead;
        }

        public GroundPoint Ahead { get; }
        public GroundPoint Astern => Ahead * -1;
        public GroundPoint Right => Ahead.RightAngleClockwise;

        public static CutFrame Across(Pound pound, double along)
        {
            return Across(new Centreline(pound.Line), along);
        }

        public static CutFrame Across(Centreline water, double along)
        {
            var origin = water.Offset(along, OnTheCentreLine);
            return new CutFrame(origin, GroundPoint.Facing(water.BearingAt(along)));
        }

        public GroundPoint At(double aheadMetres, double acrossMetres)
        {
            return origin + Ahead * aheadMetres + Right * acrossMetres;
        }

        public WorldPoint At(double aheadMetres, double acrossMetres, double heightMetres)
        {
            var place = At(aheadMetres, acrossMetres);
            return new WorldPoint(place.East, heightMetres, place.North);
        }

        public GroundRing Oblong(Span ahead, Span across)
        {
            return new GroundRing(new[]
            {
                At(ahead.From, across.From), At(ahead.To, across.From), At(ahead.To, across.To), At(ahead.From, across.To),
            });
        }
    }
}
