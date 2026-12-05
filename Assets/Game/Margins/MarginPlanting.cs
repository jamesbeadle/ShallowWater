using System;
using System.Collections.Generic;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Margins
{
    public static class MarginPlanting
    {
        private const int Seed = 1938;
        private const int TowpathSeed = 1939;
        private const double StepMetres = 0.5;
        public const double ClearOfCrossingsMetres = 12;
        private const double GrownTallShare = 0.6;

        public static IReadOnlyList<MarginTuft> Along(Bank offside)
        {
            return Grown(offside, MarginHabits.LeftToGrow, MarginGrowth.At, new Random(Seed));
        }

        public static IReadOnlyList<MarginTuft> BesideThePath(Bank towpathSide)
        {
            return Grown(towpathSide, MarginHabits.UnderTheTowingLine, TowpathFringe.At, new Random(TowpathSeed));
        }

        public static IReadOnlyList<MarginTuft> Along(IWaterside waterside, IReadOnlyList<MarginHabit> habits, Func<double, MarginGrowth> growthAt)
        {
            return Grown(waterside, habits, growthAt, new Random(Seed));
        }

        private static IReadOnlyList<MarginTuft> Grown(IWaterside bank, IReadOnlyList<MarginHabit> habits, Func<double, MarginGrowth> growthAt, Random random)
        {
            var tufts = new List<MarginTuft>();
            foreach (var along in bank.WildAlongs(StepMetres, ClearOfCrossingsMetres))
            {
                var growth = growthAt(along);
                foreach (var habit in habits) tufts.AddRange(Tufts(bank, along, habit, growth.Of(habit.Plant), random));
            }
            return tufts;
        }

        private static IEnumerable<MarginTuft> Tufts(IWaterside bank, double along, MarginHabit habit, double share, Random random)
        {
            var expected = habit.TuftsPerMetre * share * StepMetres;
            var count = (int)Math.Floor(expected + random.NextDouble());
            for (var tuft = 0; tuft < count; tuft++) yield return Tuft(bank, along + random.NextDouble() * StepMetres, habit, share, random);
        }

        private static MarginTuft Tuft(IWaterside bank, double along, MarginHabit habit, double share, Random random)
        {
            var fromTheWater = habit.FromTheWaterMetres + random.NextDouble() * habit.BandMetres * share;
            var vigour = share * (GrownTallShare + (1 - GrownTallShare) * random.NextDouble());
            var height = habit.ShortestMetres + (habit.TallestMetres - habit.ShortestMetres) * vigour;
            var width = habit.NarrowestMetres + (habit.WidestMetres - habit.NarrowestMetres) * random.NextDouble();
            return new MarginTuft(habit.Plant, bank.PointAt(along, fromTheWater), height, width, random.NextDouble());
        }
    }
}
