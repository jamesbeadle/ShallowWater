using ShallowWater.Game.Guns;
using ShallowWater.Game.Sound;
using ShallowWater.Unity.Sound;
using UnityEngine;

namespace ShallowWater.Unity.Player
{
    public sealed class ActionSounds
    {
        private const string OpeningName = "Rifle action opening";
        private const string ClosingName = "Rifle action closing";
        private const string DryFireName = "Rifle dry fire";
        private const float OpenedAfterSeconds = 0.22f;
        private const float InTheHands = 0f;

        private readonly AudioSource source;
        private readonly AudioClip closing;
        private readonly AudioClip dryFire;
        private Rifle followed;
        private bool wasLoaded;

        public ActionSounds(GameObject heldBy)
        {
            source = heldBy.AddComponent<AudioSource>();
            source.spatialBlend = InTheHands;
            source.playOnAwake = false;
            source.clip = Clips.Of(OpeningName, RifleAction.Opening(Clips.SamplesPerSecond));
            closing = Clips.Of(ClosingName, RifleAction.Closing(Clips.SamplesPerSecond));
            dryFire = Clips.Of(DryFireName, RifleAction.DryFire(Clips.SamplesPerSecond));
        }

        public void Open()
        {
            source.PlayDelayed(OpenedAfterSeconds);
        }

        public void DryFire()
        {
            source.PlayOneShot(dryFire);
        }

        public void Follow(Rifle rifle)
        {
            var hasJustLoaded = rifle == followed && rifle.IsLoaded && !wasLoaded;
            if (hasJustLoaded) source.PlayOneShot(closing);
            followed = rifle;
            wasLoaded = rifle.IsLoaded;
        }
    }
}
