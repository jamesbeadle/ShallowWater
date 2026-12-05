using ShallowWater.Game.Barns;
using ShallowWater.Game.Fields;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Steadings
{
    public static class SteadingShapes
    {
        private const double TurfAboveTheGroundMetres = 0.02;
        private const double YardAboveTheGroundMetres = 0.04;
        public const double GateStandsOpenRadians = 1.35;

        public static void Raise(SurfaceShapes surfaces, Steading steading)
        {
            var plan = new SteadingPlan(steading);
            var yard = plan.Yard;
            LayTheGround(surfaces, steading, yard);
            RunShapes.Raise(surfaces, plan.House);
            foreach (var outbuilding in plan.Outbuildings()) outbuilding.Raise(surfaces);
            foreach (var wall in plan.Walls()) wall.Raise(surfaces);
            FieldGate.Add(surfaces, plan.GateHinge, plan.GateLatch, GateStandsOpenRadians);
            foreach (var rick in plan.Ricks()) Hayrick.Stand(surfaces, OnTheGround(rick, TurfAboveTheGroundMetres));
            Midden.Heap(surfaces, OnTheGround(yard.Middle, YardAboveTheGroundMetres));
        }

        private static void LayTheGround(SurfaceShapes surfaces, Steading steading, YardLayout yard)
        {
            var turf = Heights.GroundMetres + TurfAboveTheGroundMetres;
            var cobbles = Heights.GroundMetres + YardAboveTheGroundMetres;
            surfaces.Add(Surface.Grass, LevelGround.At(steading.Outline, turf));
            surfaces.Add(Surface.Lane, Extrusion.Roof(yard.Floor, cobbles));
            surfaces.Add(Surface.Lane, Extrusion.Roof(yard.DriveBed, cobbles));
        }

        private static WorldPoint OnTheGround(GroundPoint place, double aboveTheGroundMetres)
        {
            return new WorldPoint(place.East, Heights.GroundMetres + aboveTheGroundMetres, place.North);
        }
    }
}
