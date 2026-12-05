using System;

namespace ShallowWater.Game.Sound
{
    public static class Knocks
    {
        private const double TailSeconds = 0.12;
        private const int Seed = 1938;

        public static float[] Samples(Knock[] knocks, double lastAtSeconds, double loudest, int samplesPerSecond)
        {
            var count = (int)((lastAtSeconds + TailSeconds) * samplesPerSecond);
            var random = new Random(Seed);
            var samples = new float[count];
            for (var index = 0; index < count; index++)
            {
                var time = (double)index / samplesPerSecond;
                var noise = random.NextDouble() * 2 - 1;
                foreach (var knock in knocks) samples[index] += (float)knock.At(time, noise);
            }
            return Loudness.Set(samples, loudest);
        }
    }
}
