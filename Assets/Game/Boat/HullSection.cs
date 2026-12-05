using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Boat
{
    public readonly struct HullSection
    {
        private const double AtTheSide = 0;
        private readonly double along;
        private readonly HullLines lines;

        public HullSection(double along, HullLines lines)
        {
            this.along = along;
            this.lines = lines;
        }

        public IReadOnlyList<WorldPoint> PortSide => new[] { Keel(BoatSides.Port), Gunwale(BoatSides.Port, AtTheSide) };
        public IReadOnlyList<WorldPoint> StarboardSide => new[] { Gunwale(BoatSides.Starboard, AtTheSide), Keel(BoatSides.Starboard) };
        public IReadOnlyList<WorldPoint> PortCapping => new[] { Gunwale(BoatSides.Port, AtTheSide), Gunwale(BoatSides.Port, HullShapes.PlateMetres) };
        public IReadOnlyList<WorldPoint> StarboardCapping => new[] { Gunwale(BoatSides.Starboard, HullShapes.PlateMetres), Gunwale(BoatSides.Starboard, AtTheSide) };
        public IReadOnlyList<WorldPoint> PortInside => new[] { Gunwale(BoatSides.Port, HullShapes.PlateMetres), DeckEdge(BoatSides.Port) };
        public IReadOnlyList<WorldPoint> StarboardInside => new[] { DeckEdge(BoatSides.Starboard), Gunwale(BoatSides.Starboard, HullShapes.PlateMetres) };
        public IReadOnlyList<WorldPoint> DeckAcross => new[] { DeckEdge(BoatSides.Port), DeckEdge(BoatSides.Starboard) };

        public IReadOnlyList<WorldPoint> EndOn
        {
            get
            {
                var port = BoatSides.Port;
                var starboard = BoatSides.Starboard;
                return new[] { Keel(port), Gunwale(port, AtTheSide), Gunwale(starboard, AtTheSide), Keel(starboard) };
            }
        }

        private WorldPoint Gunwale(double side, double inboard)
        {
            var across = side * (lines.HalfBeamAt(along) - inboard);
            return new WorldPoint(across, Hull.GunwaleAt(along), along + lines.RakeAt(along));
        }

        private WorldPoint DeckEdge(double side)
        {
            var deck = Hull.DeckAt(along);
            var across = side * (lines.HalfBeamAt(along) - HullShapes.PlateMetres);
            return new WorldPoint(across, deck, along + lines.RakeAt(along, deck));
        }

        private WorldPoint Keel(double side)
        {
            return new WorldPoint(side * lines.HalfBeamAt(along), Hull.KeelMetres, along);
        }
    }
}
