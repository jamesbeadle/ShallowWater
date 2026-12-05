using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Helm;
using ShallowWater.Unity.Looks;
using ShallowWater.Unity.World;
using UnityEngine;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Unity.Trapped
{
    public sealed class TrappedBoatYard
    {
        private const string FleetName = "Boats trapped by the strike";
        private const string BoatName = "Trapped boat, ";
        private const string ModelName = "Hull, cabin and hold";
        private const float Half = 0.5f;
        private const float HullHeightMetres = (float)SparrowForm.CabinCrownMetres;
        private static readonly Vector3 HullSize = new Vector3((float)BoatSize.BeamMetres, HullHeightMetres, (float)BoatSize.LengthMetres);

        private readonly CanalPound pound;
        private readonly BoatController passing;
        private readonly TrappedBoatParts parts = TrappedBoatParts.Made();
        private readonly Material smoke = SmokeLook.StoveOfAMooredBoat();
        private readonly Transform fleet = new GameObject(FleetName).transform;

        public TrappedBoatYard(CanalPound pound, BoatController passing)
        {
            this.pound = pound;
            this.passing = passing;
        }

        public void Moor(MooredBoat boat, Livery livery)
        {
            var hull = boat.Hull;
            var whereabouts = Whereabouts.Of(pound, hull.Position);
            var berth = new GameObject(BoatName + whereabouts.Words);
            berth.transform.SetParent(fleet, false);
            var model = new GameObject(ModelName).transform;
            model.SetParent(berth.transform, false);
            livery.Paint(parts.FittedTo(model));
            if (boat.IsRangeLit) LightTheRange(model);
            Harden(berth);
            var lines = new TrappedLines(fleet, new SurfaceBeneath(pound, hull));
            berth.AddComponent<Ranging>().Tend(boat, passing, lines);
        }

        private void LightTheRange(Transform model)
        {
            var foot = Stovepipes.ChimneyFoot;
            var top = new Vector3((float)foot.East, (float)(foot.Height + Stovepipes.ChimneyTopMetres), (float)foot.North);
            Plume.Rising(model, top, smoke, SmokeLook.StovePuffs);
        }

        private static void Harden(GameObject berth)
        {
            var box = berth.AddComponent<BoxCollider>();
            box.center = Vector3.up * (HullHeightMetres * Half);
            box.size = HullSize;
        }
    }
}
