using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Steadings
{
    public static class Farmsteads
    {
        public static SurfaceShapes Raised(IEnumerable<Steading> steadings)
        {
            var surfaces = new SurfaceShapes();
            foreach (var steading in steadings) SteadingShapes.Raise(surfaces, steading);
            return surfaces;
        }

        public static IEnumerable<GroundRing> Footings(IEnumerable<Steading> steadings)
        {
            return steadings.SelectMany(SteadingFootings.Of);
        }

        public static void KeepClear(KeptClear keptClear, IEnumerable<Steading> steadings)
        {
            foreach (var steading in steadings) keptClear.AroundAYard(steading.Middle, steading.ReachMetres);
        }

        public static IEnumerable<GroundLine> Drives(IEnumerable<Steading> steadings)
        {
            return steadings.Select(steading => new SteadingPlan(steading)).Select(plan => plan.Yard).Select(yard => yard.Drive);
        }
    }
}
