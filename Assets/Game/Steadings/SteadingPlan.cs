using System.Collections.Generic;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;

namespace ShallowWater.Game.Steadings
{
    public sealed class SteadingPlan
    {
        private const double HouseAlongMetres = 3;
        private const double HouseBackMetres = 6;
        private const double CartShedAlongMetres = 4;
        private const double CartShedBackMetres = 34;
        private const double CartShedLengthMetres = 14;
        private const double CartShedDepthMetres = 5.5;
        private const double RickyardAlongMetres = 28;
        private const double RickyardBackMetres = 43;
        private const double RicksBackMetres = 46;
        private static readonly double[] RicksAlongMetres = { 32, 42 };

        private readonly Plot plot;
        private readonly SteadingKind kind;

        public SteadingPlan(Steading steading)
        {
            plot = steading.Plot;
            kind = steading.Kind;
            Yard = new YardLayout(plot, kind.Yard);
        }

        public YardLayout Yard { get; }
        public Run House => Farmhouse.Of(kind.House).StandingAt(plot.At(HouseAlongMetres, HouseBackMetres), plot.Lengthways);
        public GroundPoint GateHinge => plot.At(Yard.GateLeftMetres, YardLayout.FrontMetres);
        public GroundPoint GateLatch => plot.At(Yard.GateRightMetres, YardLayout.FrontMetres);

        public IEnumerable<Outbuilding> Outbuildings()
        {
            var walling = kind.Barn;
            var wing = YardLayout.WingDepthMetres;
            var barnLength = Yard.WidthMetres + wing + (Yard.HasAnEastWing ? wing : 0);
            var barn = plot.Part(YardLayout.LeftMetres - wing, Yard.BackMetres, barnLength, ThreshingBarn.DepthMetres);
            yield return new Outbuilding(barn, (surfaces, stood) => ThreshingBarn.Raise(surfaces, stood, walling));
            var westWing = new Plot(plot.At(YardLayout.LeftMetres, YardLayout.FrontMetres), plot.Backwards, YardLayout.DepthMetres, wing);
            var cowHouse = StallRange.CowHouse;
            yield return new Outbuilding(westWing, cowHouse.Raise);
            var eastWing = new Plot(plot.At(Yard.RightMetres, Yard.BackMetres), plot.Backwards * -1, YardLayout.DepthMetres, wing);
            var shelterShed = OpenShed.ShelterShed;
            if (Yard.HasAnEastWing) yield return new Outbuilding(eastWing, shelterShed.Raise);
            foreach (var range in AcrossTheFront()) yield return range;
            var rickyard = plot.Part(RickyardAlongMetres, RickyardBackMetres, DutchBarn.LengthMetres, DutchBarn.SpanMetres);
            if (kind.HasDutchBarn) yield return new Outbuilding(rickyard, DutchBarn.Raise);
        }

        public IEnumerable<YardWall> Walls()
        {
            var front = YardLayout.FrontMetres;
            yield return new YardWall(plot.At(Yard.WallStartsMetres, front), GateHinge);
            yield return new YardWall(GateLatch, plot.At(Yard.RightMetres, front));
            if (Yard.HasAnEastWing) yield break;
            yield return new YardWall(plot.At(Yard.RightMetres, front), plot.At(Yard.RightMetres, Yard.BackMetres));
        }

        public IEnumerable<GroundPoint> Ricks()
        {
            if (kind.HasDutchBarn) yield break;
            foreach (var along in RicksAlongMetres) yield return plot.At(along, RicksBackMetres);
        }

        private IEnumerable<Outbuilding> AcrossTheFront()
        {
            if (!Yard.HasAFrontRange) yield break;
            var stableLength = YardLayout.StableAlongTheFrontMetres + YardLayout.WingDepthMetres;
            var stableCorner = plot.At(YardLayout.LeftMetres + YardLayout.StableAlongTheFrontMetres, YardLayout.FrontMetres);
            var stable = new Plot(stableCorner, plot.Lengthways * -1, stableLength, YardLayout.WingDepthMetres);
            var stables = StallRange.Stable;
            yield return new Outbuilding(stable, stables.Raise);
            var cartShed = plot.Part(CartShedAlongMetres, CartShedBackMetres, CartShedLengthMetres, CartShedDepthMetres);
            var shed = OpenShed.CartShed;
            yield return new Outbuilding(cartShed, shed.Raise);
        }
    }
}
