using ShallowWater.Game.Sound;
using ShallowWater.Unity.Sound;
using UnityEngine;

namespace ShallowWater.Unity.Helm
{
    public sealed class EngineSound : MonoBehaviour
    {
        private const int SamplesPerSecond = Clips.SamplesPerSecond;
        private const float TickoverBeatsPerSecond = 1f;
        private const float FullBeatsPerSecond = 2.4f;
        private const float QuietestBeat = 0.6f;
        private const float WaterVolume = 0.4f;
        private const float HeardFromMetres = 6f;
        private const float HeardToMetres = 250f;
        private const float AllAround = 1f;

        private BoatController helm;
        private AudioSource beats;
        private AudioSource water;
        private AudioClip beat;
        private AudioClip cough;
        private float untilTheNextBeat;
        private bool wasStopped;

        private void Start()
        {
            helm = GetComponent<BoatController>();
            beat = Clips.Of("Bolinder beat", BolinderBeat.Samples(SamplesPerSecond));
            cough = Clips.Of("Bolinder cough", BolinderBeat.Cough(SamplesPerSecond));
            beats = Source();
            water = Source();
            water.clip = Clips.Of("Water at the bow", WaterHush.Samples(SamplesPerSecond));
            water.loop = true;
            water.Play();
        }

        private void Update()
        {
            water.volume = WaterVolume * Mathf.Abs(helm.SpeedShare);
            var engine = helm.EngineState;
            var isRestarting = wasStopped && !engine.IsStopped;
            wasStopped = engine.IsStopped;
            if (engine.IsStopped) return;
            var work = Mathf.Abs((float)engine.Turns);
            var secondsBetweenBeats = 1 / Mathf.Lerp(TickoverBeatsPerSecond, FullBeatsPerSecond, work);
            if (isRestarting) Cough(secondsBetweenBeats);
            untilTheNextBeat -= Time.deltaTime;
            if (untilTheNextBeat > 0) return;
            beats.PlayOneShot(beat, Mathf.Lerp(QuietestBeat, 1, work));
            untilTheNextBeat += secondsBetweenBeats;
        }

        private void Cough(float secondsUntilTheFirstBeat)
        {
            beats.PlayOneShot(cough);
            untilTheNextBeat = secondsUntilTheFirstBeat;
        }

        private AudioSource Source()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.spatialBlend = AllAround;
            source.minDistance = HeardFromMetres;
            source.maxDistance = HeardToMetres;
            source.playOnAwake = false;
            return source;
        }
    }
}
