using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Trapped
{
    public sealed class TrappedFleet
    {
        public static readonly TrappedFleet None = new TrappedFleet(Array.Empty<MooredBoat>());

        private const double TightestSlackMetres = 0.12;
        private const double SlackRangeMetres = 0.2;
        private const double GoldenShare = 0.618;
        private const double Whole = 1;
        private const double SameBollardMetres = 0.5;

        private TrappedFleet(IReadOnlyList<MooredBoat> boats)
        {
            Boats = boats;
        }

        public IReadOnlyList<MooredBoat> Boats { get; }

        public static TrappedFleet LaidAlong(CanalPound pound)
        {
            var moorings = PoundStretches.Of(pound).Where(stretch => stretch.IsMooring).ToList();
            var boats = TrappedBerths.All.SelectMany((berth, order) =>
            {
                var slot = BerthSlot.For(berth, pound, moorings);
                return MooringUp.At(slot, berth, pound, SlackOf(order));
            });
            return new TrappedFleet(boats.ToList());
        }

        public IReadOnlyList<GroundPoint> BollardsLeftFree(CanalPound pound)
        {
            var taken = Boats.SelectMany(boat => boat.Bollards).ToList();
            var free = Bollards.AlongThe(pound).Where(bollard => !taken.Any(used => used.DistanceTo(bollard) < SameBollardMetres));
            return free.ToList();
        }

        private static double SlackOf(int order)
        {
            var share = order * GoldenShare % Whole;
            return TightestSlackMetres + SlackRangeMetres * share;
        }
    }
}
