using System;
using System.Collections.Generic;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Helm;
using ShallowWater.Unity.Looks;
using ShallowWater.Unity.Map;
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
        private const string LetteringName = "Cabin side lettering";
        private const float Half = 0.5f;
        private const float HullHeightMetres = (float)SparrowForm.CabinCrownMetres;
        private static readonly Vector3 HullSize = new Vector3((float)BoatSize.BeamMetres, HullHeightMetres, (float)BoatSize.LengthMetres);

        private readonly CanalPound pound;
        private readonly BoatController passing;
        private readonly TrappedBoatParts parts = new TrappedBoatParts();
        private readonly IReadOnlyDictionary<string, PaintedBoard> lettering = BoatLettering.ReadIfPresent();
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
            var form = boat.Form;
            livery.Paint(parts.FittedTo(model, form), form);
            Letter(model, boat.Name);
            if (boat.IsRangeLit) LightTheRange(model);
            Harden(berth);
            berth.AddComponent<Ranging>().Tend(boat, passing, RopesOf(boat));
        }

        private Action RopesOf(MooredBoat boat)
        {
            var breastRopes = new BreastRopes(fleet, boat);
            if (!boat.IsAshore) return breastRopes.Lay;
            var lines = new TrappedLines(fleet, new SurfaceBeneath(pound, boat.Hull), boat);
            return lines.Lay;
        }

        private void Letter(Transform model, string name)
        {
            var isLettered = lettering.TryGetValue(name, out var painted);
            if (!isLettered) return;
            foreach (var part in ShapeMeshes.BuildEach(LetteringName, CabinLettering.On(painted))) part.transform.SetParent(model, false);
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
