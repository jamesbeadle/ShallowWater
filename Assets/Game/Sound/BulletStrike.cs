namespace ShallowWater.Game.Sound
{
    public static class BulletStrike
    {
        private const double Dull = 0.5;
        private const double AtOnce = 0;
        private static readonly Knock[] Thump = { new Knock(AtOnce, 140, 45, 1.2), new Knock(AtOnce, 420, 120, 0.9) };

        public static float[] Samples(int samplesPerSecond)
        {
            return Knocks.Samples(Thump, AtOnce, Dull, samplesPerSecond);
        }
    }
}
