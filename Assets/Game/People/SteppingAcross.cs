using System;
using ShallowWater.Game.Shapes;
using ShallowWater.Game.Walking;

namespace ShallowWater.Game.People
{
    public readonly struct SteppingAcross
    {
        private const double PaceMetresPerSecond = 1.8;
        private const double ShortestSeconds = 0.6;
        private const double LiftMetres = 0.12;
        private const double LiftPerMetreClimbed = 0.3;
        private const double TurnedOutByShare = 0.3;
        private const double TurnsInFromShare = 0.65;
        private const double FullTurnRadians = 2 * Math.PI;
        private const double None = 0;
        private const double Whole = 1;

        private readonly WorldPoint from;
        private readonly WorldPoint to;
        private readonly double leavingBearing;
        private readonly double arrivingBearing;

        private SteppingAcross(WorldPoint from, WorldPoint to, double leavingBearing, double arrivingBearing)
        {
            this.from = from;
            this.to = to;
            this.leavingBearing = leavingBearing;
            this.arrivingBearing = arrivingBearing;
        }

        private Offset Way => Offset.Between(from, to);
        private double Metres => (to.Place - from.Place).Length;
        private double WayBearing => (to.Place - from.Place).Bearing;

        public static SteppingAcross Ashore(WorldPoint helm, WorldPoint bank, double leavingBearing)
        {
            var landing = bank.Place - helm.Place;
            return new SteppingAcross(helm, bank, leavingBearing, landing.Bearing);
        }

        public static SteppingAcross Aboard(WorldPoint bank, WorldPoint helm, double leavingBearing, double boatBearing)
        {
            return new SteppingAcross(bank, helm, leavingBearing, boatBearing);
        }

        public static double SecondsOver(double metres)
        {
            return Math.Max(ShortestSeconds, metres / PaceMetresPerSecond);
        }

        public WorldPoint PlaceAt(double share)
        {
            var way = Way;
            var lift = Math.Sin(share * Math.PI) * (LiftMetres + Math.Abs(way.Upward) * LiftPerMetreClimbed);
            var gone = way * Smoothing.Step(share) + Offset.Up * lift;
            return gone.From(from);
        }

        public double BearingAt(double share)
        {
            var turnedOut = Smoothing.Step(Math.Clamp(share / TurnedOutByShare, None, Whole));
            var turnedIn = Smoothing.Step(Math.Clamp((share - TurnsInFromShare) / (Whole - TurnsInFromShare), None, Whole));
            var facingTheWay = leavingBearing + Math.IEEERemainder(WayBearing - leavingBearing, FullTurnRadians) * turnedOut;
            return facingTheWay + Math.IEEERemainder(arrivingBearing - facingTheWay, FullTurnRadians) * turnedIn;
        }

        public FigurePose PoseAt(double share, double seconds)
        {
            var rhythm = GaitRhythm.At(PaceMetresPerSecond);
            var cycleShare = Metres * Smoothing.Step(share) / rhythm.StrideMetres;
            var striding = Travel.OnTheLevel(PaceMetresPerSecond * Math.Sin(share * Math.PI));
            return Gait.At(cycleShare, striding, seconds);
        }
    }
}
