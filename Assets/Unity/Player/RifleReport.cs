using System.Collections.Generic;
using ShallowWater.Game.Guns;
using ShallowWater.Game.Sound;
using ShallowWater.Unity.Sound;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class RifleReport
    {
        private const string ClipName = "Rifle crack";
        private const float HeardFromMetres = 10f;
        private const float HeardToMetres = 1500f;
        private const float AllAround = 1f;

        private readonly AudioSource source;
        private readonly Dictionary<Rifle, AudioClip> cracks = new Dictionary<Rifle, AudioClip>();

        public RifleReport(GameObject firedFrom)
        {
            source = firedFrom.AddComponent<AudioSource>();
            source.spatialBlend = AllAround;
            source.minDistance = HeardFromMetres;
            source.maxDistance = HeardToMetres;
            source.playOnAwake = false;
        }

        public void Fire(Rifle rifle)
        {
            source.PlayOneShot(CrackOf(rifle));
        }

        private AudioClip CrackOf(Rifle rifle)
        {
            var isMade = cracks.TryGetValue(rifle, out var crack);
            if (isMade) return crack;
            var round = rifle.Round;
            cracks[rifle] = Clips.Of(ClipName, RifleCrack.Samples(round.MuzzleEnergyJoules, Clips.SamplesPerSecond));
            return cracks[rifle];
        }
    }
}
