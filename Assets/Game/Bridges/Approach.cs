using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Bridges
{
    public sealed class Approach
    {
        private const int CurveSteps = 16;
        private const int FirstStep = 0;
        private const int WholeMetresOverTheBridge = 9;

        private readonly List<PathPoint> points = new List<PathPoint>();

        public Approach(BridgeFrame frame, double side, GroundPoint foot, GroundPoint outwardsAtTheFoot)
        {
            Side = side;
            var outwards = frame.Across * side;
            foreach (var distance in DistancesOverTheBridge()) points.Add(new PathPoint(OverTheBridge(frame, side, distance), outwards, distance));
            var curve = CurveFrom(points.Last().Place, outwards, foot, outwardsAtTheFoot);
            for (var step = 1; step < curve.Count; step++) AddOnTheCurve(curve, step, outwardsAtTheFoot);
        }

        public double Side { get; }
        public IReadOnlyList<PathPoint> Points => points;
        public double LengthMetres => points.Last().FromTheCrownMetres;

        public static GroundPoint OverTheBridge(BridgeFrame frame, double side, double fromTheCrownMetres)
        {
            return frame.On(0, BridgeForm.CrownAcrossMetres + side * fromTheCrownMetres);
        }

        private static IEnumerable<double> DistancesOverTheBridge()
        {
            var wholeMetres = Enumerable.Range(FirstStep, WholeMetresOverTheBridge).Select(metre => (double)metre);
            var corners = new[] { BridgeForm.HalfSpanMetres, BridgeForm.AbutmentsEndMetres, BridgeForm.PiersStandMetres };
            return wholeMetres.Concat(corners).Distinct().OrderBy(distance => distance);
        }

        private static List<GroundPoint> CurveFrom(GroundPoint start, GroundPoint outwards, GroundPoint foot, GroundPoint outwardsAtTheFoot)
        {
            var chord = start.DistanceTo(foot);
            var shares = Enumerable.Range(FirstStep, CurveSteps + 1).Select(step => (double)step / CurveSteps);
            return shares.Select(share => Hermite.At(start, outwards * chord, foot, outwardsAtTheFoot * chord, share)).ToList();
        }

        private void AddOnTheCurve(IReadOnlyList<GroundPoint> curve, int step, GroundPoint outwardsAtTheFoot)
        {
            var isTheFoot = step == curve.Count - 1;
            var onwards = isTheFoot ? outwardsAtTheFoot : (curve[step + 1] - curve[step - 1]).Normalised;
            var fromTheCrown = points.Last().FromTheCrownMetres + curve[step].DistanceTo(curve[step - 1]);
            points.Add(new PathPoint(curve[step], onwards, fromTheCrown));
        }
    }
}
