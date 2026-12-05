using ShallowWater.Game.Guns;
using ShallowWater.Game.Missions;
using ShallowWater.Unity.Map;
using ShallowWater.Unity.World;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class Gunfire
    {
        private readonly RifleReport report;
        private readonly ActionSounds action;
        private readonly Wildlife wildlife;
        private readonly BulletsInFlight inFlight;

        public Gunfire(GameObject firedFrom, Wildlife quarry, FarmJob farmJob)
        {
            report = new RifleReport(firedFrom);
            action = new ActionSounds(firedFrom);
            wildlife = quarry;
            inFlight = new BulletsInFlight(quarry, farmJob, new BulletThud(firedFrom.transform));
        }

        public void Work(Rifle rifle, float seconds)
        {
            action.Follow(rifle);
            inFlight.Fly(seconds);
        }

        public bool Fire(Rifle rifle, Transform sights)
        {
            if (rifle.IsEmpty) action.DryFire();
            if (!rifle.IsLoaded) return false;
            rifle.Fire();
            report.Fire(rifle);
            action.Open();
            var eye = WorldVectors.PointOf(sights.position);
            inFlight.Add(rifle.Fired(eye, WorldVectors.OffsetOf(sights.forward)));
            wildlife.Startle(eye);
            return true;
        }
    }
}
