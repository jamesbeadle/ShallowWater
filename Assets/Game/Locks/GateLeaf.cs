using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public readonly struct GateLeaf
    {
        private const double SquareOn = 0;
        private const double Reversed = -1;

        private readonly GroundPoint heel;
        private readonly GroundPoint lengthways;
        private readonly GroundPoint downstream;

        public GateLeaf(GroundPoint heel, GroundPoint head, GroundPoint downTheCut)
        {
            this.heel = heel;
            lengthways = (head - heel).Normalised;
            LengthMetres = heel.DistanceTo(head);
            var square = lengthways.RightAngleClockwise;
            var isSquareDownstream = square.Dot(downTheCut) > SquareOn;
            downstream = isSquareDownstream ? square : square * Reversed;
        }

        public double LengthMetres { get; }

        public GroundPoint At(double fromTheHeelMetres, double downstreamMetres)
        {
            return heel + lengthways * fromTheHeelMetres + downstream * downstreamMetres;
        }

        public WorldPoint At(double fromTheHeelMetres, double downstreamMetres, double heightMetres)
        {
            var place = At(fromTheHeelMetres, downstreamMetres);
            return new WorldPoint(place.East, heightMetres, place.North);
        }

        public GroundRing Slab(Span fromTheHeel, Span downstreamOfTheLeaf)
        {
            return new GroundRing(new[]
            {
                At(fromTheHeel.From, downstreamOfTheLeaf.From), At(fromTheHeel.To, downstreamOfTheLeaf.From),
                At(fromTheHeel.To, downstreamOfTheLeaf.To), At(fromTheHeel.From, downstreamOfTheLeaf.To),
            });
        }
    }
}
