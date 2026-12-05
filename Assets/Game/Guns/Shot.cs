using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Wildlife;

namespace ShallowWater.Game.Guns
{
    public static class Shot
    {
        private const double PassesCloseWithinMetres = 1.5;

        public static Quarry Hit(Flight flight, IEnumerable<Quarry> targets)
        {
            return targets.Where(target => flight.MissMetres(target.Position) < target.BodyRadiusMetres)
                .OrderBy(target => flight.AlongTo(target.Position))
                .FirstOrDefault();
        }

        public static IReadOnlyList<Quarry> PassedCloseTo(Flight flight, IEnumerable<Quarry> targets)
        {
            return targets.Where(target => flight.MissMetres(target.Position) < PassesCloseWithinMetres).ToList();
        }
    }
}
