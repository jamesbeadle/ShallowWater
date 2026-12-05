using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Barns;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;

namespace ShallowWater.Game.Steadings
{
    public static class SteadingFootings
    {
        private const int MoundSides = 12;

        public static IEnumerable<GroundRing> Of(Steading steading)
        {
            var plan = new SteadingPlan(steading);
            var yard = plan.Yard;
            var buildings = RunFootings.Of(plan.House).Concat(plan.Outbuildings().Select(outbuilding => outbuilding.Footing));
            var walls = plan.Walls().Select(wall => wall.Footing);
            var gate = FieldGate.Footings(plan.GateHinge, plan.GateLatch, SteadingShapes.GateStandsOpenRadians);
            var ricks = plan.Ricks().Select(rick => Footprints.Round(rick, Hayrick.RadiusMetres, MoundSides));
            var midden = Footprints.Round(yard.Middle, Midden.RadiusMetres, MoundSides);
            return buildings.Concat(walls).Concat(gate).Concat(ricks).Append(midden);
        }
    }
}
