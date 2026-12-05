namespace ShallowWater.Game.Sound
{
    public static class RifleAction
    {
        private const double Quiet = 0.22;
        private const double Quieter = 0.14;
        private const double AtOnce = 0;
        private const double HomeAfterSeconds = 0.16;
        private static readonly Knock[] Opened = { new Knock(AtOnce, 2300, 110, 0.6), new Knock(0.05, 1500, 80, 0.8) };
        private static readonly Knock[] Closed = { new Knock(AtOnce, 1700, 90, 0.7), new Knock(HomeAfterSeconds, 2900, 140, 0.5) };
        private static readonly Knock[] HammerOnNothing = { new Knock(AtOnce, 3400, 160, 0.4) };

        public static float[] Opening(int samplesPerSecond)
        {
            return Knocks.Samples(Opened, AtOnce, Quiet, samplesPerSecond);
        }

        public static float[] Closing(int samplesPerSecond)
        {
            return Knocks.Samples(Closed, HomeAfterSeconds, Quiet, samplesPerSecond);
        }

        public static float[] DryFire(int samplesPerSecond)
        {
            return Knocks.Samples(HammerOnNothing, AtOnce, Quieter, samplesPerSecond);
        }
    }
}
