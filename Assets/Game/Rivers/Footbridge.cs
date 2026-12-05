using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public readonly struct Footbridge
    {
        private const double LandingOnTheBankMetres = 0.5;
        private const int BankTop = 2;
        private const double Half = 0.5;

        private readonly Watercourse water;
        private readonly GroundPoint centre;
        private readonly GroundPoint across;

        public Footbridge(Watercourse water, Station station)
        {
            this.water = water;
            var spread = station.Spread;
            centre = station.Centre;
            across = spread.Normalised;
            Along = station.Along;
            WaterMetres = station.WaterMetres;
            var left = RiverSection.BankOf(water, station, RiverSection.LeftSide)[BankTop];
            var right = RiverSection.BankOf(water, station, RiverSection.RightSide)[BankTop];
            var slant = spread.Length;
            Deck = new Span(left.Offset * slant - LandingOnTheBankMetres, right.Offset * slant + LandingOnTheBankMetres);
        }

        public double Along { get; }
        public double WaterMetres { get; }
        public Span Deck { get; }

        public bool IsOver(Reach reach)
        {
            var foot = reach.Foot;
            var head = reach.Head;
            var isWithin = Along > foot.Along && Along < head.Along;
            return isWithin && reach.Water == water;
        }

        public GroundRing Timber(Span acrossTheBrook, Span upstream)
        {
            var middle = centre + across * acrossTheBrook.Middle + across.RightAngleClockwise * -upstream.Middle;
            return Footprints.Oblong(middle, across, acrossTheBrook.Length * Half, upstream.Length * Half);
        }
    }
}
