using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Bridges
{
    public sealed class DeckLine
    {
        private const double Offside = -PoundLimits.TowpathSide;
        private const double OnTheCentreline = 0;
        public static readonly double[] Sides = { PoundLimits.TowpathSide, Offside };

        private readonly Dictionary<double, DeckProfile> profiles = new Dictionary<double, DeckProfile>();
        private readonly List<DeckStation> stations = new List<DeckStation>();

        private DeckLine(BridgeSite site, Approach towpathSide, Approach offside)
        {
            profiles[PoundLimits.TowpathSide] = new DeckProfile(towpathSide.LengthMetres, site.FootMetres);
            profiles[Offside] = new DeckProfile(offside.LengthMetres, site.FootMetres);
            foreach (var point in towpathSide.Points.Skip(1).Reverse()) stations.Add(Station(site, point, PoundLimits.TowpathSide));
            foreach (var point in offside.Points) stations.Add(Station(site, point, Offside));
        }

        public IReadOnlyList<DeckStation> Stations => stations;

        public static DeckLine Over(BridgeSite site, BridgeFrame frame)
        {
            return new DeckLine(site, Towards(site, frame, PoundLimits.TowpathSide), Towards(site, frame, Offside));
        }

        public double HeightAt(double fromTheCrownMetres)
        {
            var side = fromTheCrownMetres < 0 ? PoundLimits.TowpathSide : Offside;
            return profiles[side].HeightAt(fromTheCrownMetres);
        }

        public DeckStation AtThePier(double side)
        {
            return stations.First(station => station.FromTheCrownMetres == side * BridgeForm.PiersStandMetres);
        }

        public GroundLine Centreline => new GroundLine(stations.Select(station => station.Centre));

        public IReadOnlyList<DeckStation> Beyond(double side, double fromTheCrownMetres)
        {
            return stations.Where(station => station.IsBeyond(side, fromTheCrownMetres)).ToList();
        }

        private DeckStation Station(BridgeSite site, PathPoint point, double side)
        {
            var onwards = point.Outwards * (side * Offside);
            var fromTheCrown = point.FromTheCrownMetres * side * Offside;
            var width = DeckWidth.At(site, point.FromTheCrownMetres, profiles[side].LengthMetres);
            return new DeckStation(point.Place, onwards.RightAngleClockwise, fromTheCrown, HeightAt(fromTheCrown), width);
        }

        private static Approach Towards(BridgeSite site, BridgeFrame frame, double side)
        {
            if (!site.CarriesARoad) return AlongATrack(frame, side);
            var road = site.Road;
            var alongTheRoad = GroundPoint.Facing(road.BearingAt(site.AlongTheRoad));
            var sense = Math.Sign(alongTheRoad.Dot(frame.Across)) * side * Offside;
            var footAlong = site.AlongTheRoad + sense * BridgeForm.RampAlongTheRoadMetres;
            return new Approach(frame, side, road.At(footAlong, OnTheCentreline), GroundPoint.Facing(road.BearingAt(footAlong)) * sense);
        }

        private static Approach AlongATrack(BridgeFrame frame, double side)
        {
            var foot = Approach.OverTheBridge(frame, side, BridgeForm.TrackRampMetres);
            return new Approach(frame, side, foot, frame.Across * side);
        }
    }
}
