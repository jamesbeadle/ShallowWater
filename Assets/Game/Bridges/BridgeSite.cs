using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Roads;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public sealed class BridgeSite
    {
        private static readonly RoadClass Track = RoadClasses.Lane;

        public BridgeSite(BridgeEntry entry, double along, Road road, double alongTheRoad)
        {
            Entry = entry;
            Along = along;
            Road = road;
            AlongTheRoad = alongTheRoad;
        }

        public BridgeEntry Entry { get; }
        public string Title => Entry.Title;
        public double Along { get; }
        public Road Road { get; }
        public double AlongTheRoad { get; }
        public bool CarriesARoad => Road != null;
        public double FootHalfWidthMetres => CarriesARoad ? Road.HalfWidthMetres : BridgeForm.TrackHalfWidthMetres;
        public double DeckHalfWidthMetres => Math.Min(FootHalfWidthMetres, BridgeForm.RoadDeckHalfWidthMetres);
        public double BarrelHalfLengthMetres => DeckHalfWidthMetres + BridgeForm.WallThicknessMetres;
        public double FootMetres => CarriesARoad ? Road.HeightMetres : Track.HeightMetres;
        public ChannelNeck Neck => new ChannelNeck(Along, BarrelHalfLengthMetres);
        public Span CarriedSpan => Span.Around(AlongTheRoad, BridgeForm.RampAlongTheRoadMetres);
        public Surface Carriageway => CarriesARoad ? Road.Surface : Surface.Lane;
        public Surface Walls => Entry.IsLimewashed ? Surface.Limewash : Surface.Brickwork;
        public void TakeItsRoad()
        {
            if (CarriesARoad) Road.LeaveToABridge(CarriedSpan);
        }

        public Surface Ring => Entry.IsLimewashed ? Surface.Limewash : Surface.ArchRing;
    }
}
