using System.Linq;
using NUnit.Framework;
using ShallowWater.Game.Railways;

namespace ShallowWater.Tests
{
    public sealed class RailwayCoveringsTests
    {
        private const double Tolerance = 0.001;

        [Test]
        public void CoveringReachesTheBankFoot()
        {
            var railway = Lines.RunningNorthAt(Lines.HighBankMetres);
            var line = railway.Line;
            var footOfTheBank = TrackBed.CessEdgeMetres + Lines.HighBankMetres * TrackBed.BatterRunPerMetre;

            var coverings = RailwayCoverings.Over(railway).ToList();
            var covered = coverings.Select(covering => covering.Line);

            Assert.That(coverings.Select(covering => covering.HalfWidthMetres), Is.All.EqualTo(footOfTheBank).Within(Tolerance));
            Assert.That(covered.Sum(piece => piece.SegmentCount), Is.EqualTo(line.SegmentCount));
        }
    }
}
