using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Margins;
using ShallowWater.Game.Pound;

namespace ShallowWater.Tests
{
    public static class WindingCut
    {
        public const double RoadAlong = 2000;
        private const double NorthEndMetres = 4000;
        private const double PastFazeleyMetres = 2000;
        private const double PointSpacingMetres = 10;
        private const double RoadReachMetres = 300;

        private static readonly GroundPoint Hopwas = LandmarkPlaces.Of(Landmark.HopwasBridge);
        private static readonly GroundPoint Fazeley = LandmarkPlaces.Of(Landmark.FazeleyJunction);
        private static readonly GroundPoint NorthEnd = new GroundPoint(Hopwas.East, NorthEndMetres);
        private static readonly GroundPoint SouthEnd = Fazeley + (Fazeley - Hopwas).Normalised * PastFazeleyMetres;

        public static readonly Pound Pound = Pound.HuddlesfordToFazeley(new GroundLine(Leg(NorthEnd, Hopwas).Concat(Leg(Hopwas, SouthEnd))));
        public static readonly GroundLine RoadAcross = EastToWest(0);
        public static readonly GroundLine RoadFarOff = EastToWest(RoadReachMetres);
        public static readonly double HalfWidth = Pound.HalfWidth;
        public static readonly IReadOnlyList<Stretch> Stretches = PoundStretches.Of(Pound);

        public static Bank OffsideWith(params GroundLine[] crossers)
        {
            return Bank.Offside(Pound, Crossings.Of(Pound.Line, crossers));
        }

        public static Bank TowpathSideWith(params GroundLine[] crossers)
        {
            return Bank.TowpathSide(Pound, Crossings.Of(Pound.Line, crossers));
        }

        public static bool IsOnAHardEdge(WaterPosition water)
        {
            var around = Stretches.Where(stretch => stretch.IsAround(water.Along));
            return around.All(stretch => stretch.HasHardEdge || stretch.IsAtAnArmMouth);
        }

        public static WaterPosition WaterAt(GroundPoint place)
        {
            return Pound.WaterPositionAt(place);
        }

        private static IEnumerable<GroundPoint> Leg(GroundPoint from, GroundPoint to)
        {
            var steps = (int)Math.Ceiling(from.DistanceTo(to) / PointSpacingMetres);
            return Enumerable.Range(0, steps + 1).Select(step => from + (to - from) * ((double)step / steps));
        }

        private static GroundLine EastToWest(double northOfTheCrossingMetres)
        {
            var north = NorthEndMetres - RoadAlong + northOfTheCrossingMetres;
            var ends = new[] { -RoadReachMetres, 0, RoadReachMetres };
            return new GroundLine(ends.Select(east => new GroundPoint(Hopwas.East + east, north)));
        }
    }
}
