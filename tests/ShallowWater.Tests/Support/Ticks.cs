using System;

namespace ShallowWater.Tests
{
    public static class Ticks
    {
        public const double StepSeconds = 0.02;

        public static void For(double seconds, Action<double> work)
        {
            var steps = (int)Math.Round(seconds / StepSeconds);
            for (var step = 0; step < steps; step++) work(StepSeconds);
        }
    }
}
