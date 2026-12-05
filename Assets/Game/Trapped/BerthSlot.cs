using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Trapped
{
    public readonly struct BerthSlot
    {
        private const double Half = 0.5;
        private const double BollardsToTheLine = 1.5;
        private const int BollardsBeyondEachEnd = 1;
        public const double LineLeadMetres = BollardsToTheLine * Bollards.SpacingMetres;

        private BerthSlot(double along, double heading)
        {
            Along = along;
            Heading = heading;
        }

        public double Along { get; }
        public double Heading { get; }
        public double WaterSide => Heading * BoatSides.Starboard;
        public double BowBollardAlong => Along + Heading * LineLeadMetres;
        public double SternBollardAlong => Along - Heading * LineLeadMetres;

        public static BerthSlot For(Berth berth, CanalPound pound, IReadOnlyList<Stretch> moorings)
        {
            var place = berth.Place;
            var wanted = pound.AlongOf(place.Landmark) + place.MetresSouth;
            var mooring = moorings.First(stretch => stretch.IsAround(wanted));
            var between = BetweenTheBollardsOf(mooring.Span);
            var nearest = between.OrderBy(along => System.Math.Abs(along - wanted)).First();
            return new BerthSlot(nearest, berth.Heading);
        }

        private static IEnumerable<double> BetweenTheBollardsOf(Span mooring)
        {
            var bollards = Bollards.PlacesAlong(mooring).ToList();
            var lastWithOneBeyond = bollards.Count - BollardsBeyondEachEnd - 1;
            for (var bollard = BollardsBeyondEachEnd; bollard < lastWithOneBeyond; bollard++)
            {
                yield return (bollards[bollard] + bollards[bollard + 1]) * Half;
            }
        }
    }
}
