using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Rivers
{
    public readonly struct Station
    {
        public const double NoSide = 0;

        public Station(GroundPoint centre, GroundPoint spread, double along, double bend, double waterMetres)
            : this(centre, spread, along, bend, waterMetres, NoSide)
        {
        }

        private Station(GroundPoint centre, GroundPoint spread, double along, double bend, double waterMetres, double openSide)
        {
            Centre = centre;
            Spread = spread;
            Along = along;
            Bend = bend;
            WaterMetres = waterMetres;
            OpenSide = openSide;
        }

        public GroundPoint Centre { get; }
        public GroundPoint Spread { get; }
        public double Along { get; }
        public double Bend { get; }
        public double WaterMetres { get; }
        public double OpenSide { get; }

        public bool IsOpenOn(double side)
        {
            return OpenSide == side;
        }

        public Station OpenedOn(double side)
        {
            return new Station(Centre, Spread, Along, Bend, WaterMetres, side);
        }

        public Station WithWaterAt(double waterMetres)
        {
            return new Station(Centre, Spread, Along, Bend, waterMetres, OpenSide);
        }

        public Station PartWayTo(Station next, double fraction)
        {
            var centre = Centre + (next.Centre - Centre) * fraction;
            var spread = Spread + (next.Spread - Spread) * fraction;
            var along = Along + (next.Along - Along) * fraction;
            var bend = Bend + (next.Bend - Bend) * fraction;
            var water = WaterMetres + (next.WaterMetres - WaterMetres) * fraction;
            return new Station(centre, spread, along, bend, water);
        }
    }
}
