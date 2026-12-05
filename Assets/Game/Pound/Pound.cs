using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Pound
{
    public sealed class Pound
    {
        private const double HuddlesfordAlong = 0;

        private readonly Centreline centreline;
        private IReadOnlyList<ChannelNeck> necks = new ChannelNeck[0];

        public Pound(Centreline centreline, double halfWidth)
        {
            this.centreline = centreline;
            HalfWidth = halfWidth;
        }

        public static Pound HuddlesfordToFazeley(GroundLine centreline)
        {
            return new Pound(new Centreline(centreline), PoundLimits.ChannelHalfWidthMetres);
        }

        public double HalfWidth { get; }
        public double LengthMetres => centreline.LengthMetres;
        public GroundLine Line => centreline.Line;
        public IReadOnlyList<ChannelNeck> Necks => necks;
        public double PlanksAlong => PoundLimits.PlanksFromHuddlesfordMetres;
        public double LockGatesAlong => LengthMetres - PoundLimits.LockGatesFromGlascoteMetres;

        public void NarrowAt(IEnumerable<ChannelNeck> bridgeHoles)
        {
            necks = bridgeHoles.ToList();
        }

        public double HalfWidthAt(double along)
        {
            foreach (var neck in necks)
            {
                if (neck.Reach.IsAround(along)) return neck.HalfWidthAt(along);
            }
            return HalfWidth;
        }

        public bool IsUnderABridge(double along)
        {
            return necks.Any(neck => neck.Barrel.IsAround(along));
        }

        public WaterPosition KeptAfloat(WaterPosition position)
        {
            var along = Math.Clamp(position.Along, PlanksAlong, LockGatesAlong);
            var halfWidth = HalfWidthAt(along);
            var across = Math.Clamp(position.Across, -halfWidth, halfWidth);
            return new WaterPosition(along, across);
        }

        public WaterPosition WaterPositionAt(GroundPoint point)
        {
            return centreline.NearestWithin(point, centreline.Whole);
        }

        public WaterPosition WaterPositionWithin(GroundPoint point, Span span)
        {
            return centreline.NearestWithin(point, span);
        }

        public GroundPoint GroundPointAt(WaterPosition position)
        {
            return centreline.Offset(position.Along, position.Across);
        }

        public double BearingAt(double along)
        {
            return centreline.BearingAt(along);
        }

        public double AlongOf(Landmark landmark)
        {
            if (landmark == Landmark.HuddlesfordJunction) return HuddlesfordAlong;
            if (landmark == Landmark.GlascoteLocks) return LengthMetres;
            var place = LandmarkPlaces.Of(landmark);
            return WaterPositionAt(place).Along;
        }

        public GroundLine LineAlong(Span span)
        {
            return CentrelinePiece.Between(centreline, span);
        }
    }
}
