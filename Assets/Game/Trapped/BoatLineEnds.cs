using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Game.Trapped
{
    public static class BoatLineEnds
    {
        private static readonly double[] Sides = { BoatSides.Port, BoatSides.Starboard };

        public static LineEnd Bow(BoatMotion hull)
        {
            return new LineEnd(BowLine.StudOn(hull), ForeEnd.StudRadiusMetres);
        }

        public static LineEnd Stern(BoatMotion hull, BoatForm form, GroundPoint towards)
        {
            var dollies = Sides.Select(side => Dollies.On(side, form.Lines));
            var nearest = dollies.OrderBy(dolly => hull.PointOf(dolly).DistanceTo(towards)).First();
            return new LineEnd(SternLine.TieOn(hull, nearest), Dollies.RadiusMetres);
        }
    }
}
