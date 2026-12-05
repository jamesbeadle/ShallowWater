using System.Collections.Generic;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Missions;
using ShallowWater.Game.Wildlife;
using ShallowWater.Unity.World;

namespace ShallowWater.Unity.Player
{
    public sealed class BulletsInFlight
    {
        private const float StoodStill = 0;

        private readonly List<Bullet> flying = new List<Bullet>();
        private readonly Wildlife wildlife;
        private readonly FarmJob job;
        private readonly BulletThud thud;

        public BulletsInFlight(Wildlife quarry, FarmJob farmJob, BulletThud bulletThud)
        {
            wildlife = quarry;
            job = farmJob;
            thud = bulletThud;
        }

        public void Add(Bullet bullet)
        {
            flying.Add(bullet);
        }

        public void Fly(float seconds)
        {
            if (seconds <= StoodStill) return;
            flying.RemoveAll(bullet => HasLanded(bullet, seconds));
        }

        private bool HasLanded(Bullet bullet, float seconds)
        {
            var flown = bullet.Fly(seconds);
            var reached = SightLine.Reach(flown);
            var isStopped = reached.LengthMetres < flown.LengthMetres;
            var struck = Shot.Hit(reached, wildlife.Alive);
            if (struck != null) return HasKilled(struck, bullet);
            wildlife.Flush(Shot.PassedCloseTo(reached, wildlife.Alive), reached.From);
            if (isStopped) thud.At(reached.To);
            return isStopped || bullet.IsSpent;
        }

        private bool HasKilled(Quarry struck, Bullet bullet)
        {
            thud.At(struck.Position);
            wildlife.Struck(struck, bullet.Blow);
            job.Killed(struck);
            return true;
        }
    }
}
