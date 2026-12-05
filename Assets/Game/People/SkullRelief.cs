namespace ShallowWater.Game.People
{
    public static class SkullRelief
    {
        private const double OnTheMidline = 0;

        public static readonly Swelling[] Swellings =
        {
            new Swelling(0.004, 0.33, 0.172, 0.3, 0.01), new Swelling(-0.009, 0.345, 0.153, 0.2, 0.011),
            new Swelling(0.005, 0.8, 0.132, 0.3, 0.016), new Swelling(0.006, 1.35, 0.068, 0.3, 0.02),
            new Swelling(-0.003, 1.05, 0.185, 0.3, 0.02), new Swelling(0.005, OnTheMidline, 0.06, 0.3, 0.014),
            new Swelling(0.003, OnTheMidline, 0.1, 0.4, 0.018), new Swelling(-0.003, OnTheMidline, 0.078, 0.25, 0.007),
            new Swelling(0.003, OnTheMidline, 0.17, 0.12, 0.01), new Swelling(0.004, OnTheMidline, 0.012, 0.18, 0.012)
        };
    }
}
