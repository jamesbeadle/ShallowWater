using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Bridges
{
    public static class WallStations
    {
        public const double TowardsTheTowpath = -1;
        public const double TowardsTheOffside = 1;
        private const int FirstStep = 0;
        private const double WingStepMetres = 1;
        private static readonly int WingSteps = (int)(BridgeForm.WingMetres / WingStepMetres);
        public static readonly double[] Ends = { TowardsTheTowpath, TowardsTheOffside };

        public static IReadOnlyList<double> AlongAWing
        {
            get
            {
                var steps = Enumerable.Range(FirstStep, WingSteps + 1);
                return steps.Select(step => BridgeForm.AbutmentsEndMetres + step * WingStepMetres).ToList();
            }
        }

        public static IReadOnlyList<double> OverTheArch => ArchCurve.Extrados.Select(point => point.FromTheCrownMetres).ToList();

        public static IReadOnlyList<double> All
        {
            get
            {
                var towpathWing = AlongAWing.Select(distance => -distance).Reverse();
                return towpathWing.Concat(OverTheArch).Concat(AlongAWing).ToList();
            }
        }

        public static IReadOnlyList<double> BesideTheArch(double end)
        {
            var fromTheRing = new[] { ArchCurve.ExtradosHalfSpanMetres }.Concat(AlongAWing);
            return fromTheRing.Select(distance => distance * end).ToList();
        }
    }
}
