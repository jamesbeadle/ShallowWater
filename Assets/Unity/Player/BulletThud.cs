using ShallowWater.Game.Shapes;
using ShallowWater.Game.Sound;
using ShallowWater.Unity.Map;
using ShallowWater.Unity.Sound;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class BulletThud
    {
        private const string ClipName = "Bullet strike";
        private const float SoundMetresPerSecond = 343f;
        private const float HeardFromMetres = 3f;
        private const float HeardToMetres = 300f;
        private const float AllAround = 1f;
        private const float LingersSeconds = 0.2f;

        private readonly Transform listener;
        private readonly AudioClip thud;

        public BulletThud(Transform heardFrom)
        {
            listener = heardFrom;
            thud = Clips.Of(ClipName, BulletStrike.Samples(Clips.SamplesPerSecond));
        }

        public void At(WorldPoint place)
        {
            var struck = new GameObject(ClipName);
            var placement = struck.transform;
            placement.position = WorldVectors.Of(place);
            var source = struck.AddComponent<AudioSource>();
            source.clip = thud;
            source.spatialBlend = AllAround;
            source.minDistance = HeardFromMetres;
            source.maxDistance = HeardToMetres;
            var heardAfterSeconds = Vector3.Distance(listener.position, placement.position) / SoundMetresPerSecond;
            source.PlayDelayed(heardAfterSeconds);
            Object.Destroy(struck, heardAfterSeconds + thud.length + LingersSeconds);
        }
    }
}
