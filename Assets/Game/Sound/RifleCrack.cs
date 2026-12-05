using System;

namespace ShallowWater.Game.Sound
{
    public static class RifleCrack
    {
        private const double LengthSeconds = 1.1;
        private const double AttackSeconds = 0.0008;
        private const double CrackDecayPerSecond = 60;
        private const double ReportDecayPerSecond = 14;
        private const double RookRifleJoules = 290;
        private const double RookRifleHertz = 62;
        private const double RookRifleReportShare = 0.55;
        private const double Loudest = 0.9;
        private const double CubeRoot = 1.0 / 3;
        private const double FourthRoot = 0.25;
        private const double FullTurnRadians = 2 * Math.PI;
        private const int Seed = 1938;
        private static readonly Echo[] Echoes = { new Echo(0.12, 0.22, 9), new Echo(0.41, 0.1, 5) };

        public static float[] Samples(double muzzleEnergyJoules, int samplesPerSecond)
        {
            var weight = muzzleEnergyJoules / RookRifleJoules;
            var count = (int)(LengthSeconds * samplesPerSecond);
            var random = new Random(Seed);
            var samples = new float[count];
            for (var index = 0; index < count; index++)
            {
                var time = (double)index / samplesPerSecond;
                var noise = random.NextDouble() * 2 - 1;
                var attack = Math.Min(1, time / AttackSeconds);
                samples[index] = (float)(attack * (Crack(time, noise, weight) + Rolling(time, noise)));
            }
            return Loudness.Set(samples, Loudest * Math.Min(1, Math.Pow(weight, FourthRoot)));
        }

        private static double Crack(double time, double noise, double weight)
        {
            var crack = noise * Math.Exp(-time * CrackDecayPerSecond / Math.Sqrt(weight));
            var hertz = RookRifleHertz / Math.Pow(weight, CubeRoot);
            var share = RookRifleReportShare * Math.Sqrt(weight);
            var report = Math.Sin(FullTurnRadians * hertz * time) * Math.Exp(-time * ReportDecayPerSecond) * share;
            return crack + report;
        }

        private static double Rolling(double time, double noise)
        {
            var rolling = 0.0;
            foreach (var echo in Echoes) rolling += echo.At(time, noise);
            return rolling;
        }
    }
}
