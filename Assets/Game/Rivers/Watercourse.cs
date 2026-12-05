using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public sealed class Watercourse
    {
        private const double NotMeasured = 0;

        public Watercourse(string kind, GroundLine line, double widthMetres)
        {
            Kind = kind;
            Line = line;
            Channel = Channels.For(kind);
            var isMeasured = widthMetres > NotMeasured;
            WidthMetres = isMeasured ? widthMetres : Channel.UsualWidthMetres;
        }

        public string Kind { get; }
        public GroundLine Line { get; }
        public Channel Channel { get; }
        public double WidthMetres { get; }
        public bool IsDrawable => Line.IsDrawable;
        public bool IsARiver => Kind == LineKinds.River;
        public bool IsABrook => Kind == LineKinds.Brook;
        public double ReachMetres => RiverSection.WidestReachOf(WidthMetres);
        public double WaterMetres => Channel.WaterMetres;
        public Surface WaterSurface => Channel.Water;

        public Watercourse Along(GroundLine shortened)
        {
            return new Watercourse(Kind, shortened, WidthMetres);
        }
    }
}
