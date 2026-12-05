using System;
using ShallowWater.Game.Woods;

namespace ShallowWater.Game.Margins
{
    public sealed class WatersideStand
    {
        private const double StoolShare = 0.3;
        private const double WillowShare = 0.12;
        private const double LoneWillowShare = 0.5;

        private static readonly WatersideStand Alder = new WatersideStand(AlderHabits.Waterside, 5, 1.1, 1.2);
        private static readonly WatersideStand AlderStool = new WatersideStand(AlderHabits.Stool, 4, 1.0, 1.2);
        private static readonly WatersideStand CrackWillow = new WatersideStand(WillowHabits.Crack, 11, 1.6, 0.8);
        public static readonly WatersideStand PollardRow = new WatersideStand(WillowHabits.Pollard, 7, 1.6, 0.15);

        private WatersideStand(Habit habit, double spacingMetres, double fromTheWaterMetres, double stagger)
        {
            Habit = habit;
            SpacingMetres = spacingMetres;
            FromTheWaterMetres = fromTheWaterMetres;
            Stagger = stagger;
        }

        public Habit Habit { get; }
        public double SpacingMetres { get; }
        public double FromTheWaterMetres { get; }
        public double Stagger { get; }

        public static WatersideStand InATreeLine(Random random)
        {
            var roll = random.NextDouble();
            if (roll < WillowShare) return CrackWillow;
            return roll < WillowShare + StoolShare ? AlderStool : Alder;
        }

        public static WatersideStand Alone(Random random)
        {
            return random.NextDouble() < LoneWillowShare ? CrackWillow : Alder;
        }
    }
}
