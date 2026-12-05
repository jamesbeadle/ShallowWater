using System;
using System.Collections.Generic;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Margins
{
    public static class MarginPlanting
    {
        private const int Seed = 1938;
        private const double StepMetres = 0.5;
        public const double ClearOfCrossingsMetres = 12;
        private const double GrownTallShare = 0.6;

        public static IReadOnlyList<MarginTuft> Along(Offside offside)
        {
            var random = new Random(Seed);
            var tufts = new List<MarginTuft>();
            foreach (var along in offside.WildAlongs(StepMetres, ClearOfCrossingsMetres))
            {
                var growth = MarginGrowth.At(along);
                foreach (var habit in MarginHabits.All) tufts.AddRange(Tufts(offside, along, habit, growth.Of(habit.Plant), random));
            }
            return tufts;
        }

        private static IEnumerable<MarginTuft> Tufts(Offside offside, double along, MarginHabit habit, double share, Random random)
        {
            var expected = habit.TuftsPerMetre * share * StepMetres;
            var count = (int)Math.Floor(expected + random.NextDouble());
            for (var tuft = 0; tuft < count; tuft++) yield return Tuft(offside, along + random.NextDouble() * StepMetres, habit, share, random);
        }

        private static MarginTuft Tuft(Offside offside, double along, MarginHabit habit, double share, Random random)
        {
            var fromTheWater = habit.FromTheWaterMetres + random.NextDouble() * habit.BandMetres * share;
            var vigour = share * (GrownTallShare + (1 - GrownTallShare) * random.NextDouble());
            var height = habit.ShortestMetres + (habit.TallestMetres - habit.ShortestMetres) * vigour;
            var width = habit.NarrowestMetres + (habit.WidestMetres - habit.NarrowestMetres) * random.NextDouble();
            return new MarginTuft(habit.Plant, offside.PointAt(along, fromTheWater), height, width, random.NextDouble());
        }
    }
}
