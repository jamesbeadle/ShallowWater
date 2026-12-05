using System.Collections.Generic;

namespace ShallowWater.Game.Margins
{
    public static class MarginHabits
    {
        public static readonly MarginHabit Reed = new MarginHabit
        {
            Plant = MarginPlant.Reed, TuftsPerMetre = 7, FromTheWaterMetres = 0.1, BandMetres = 1.3,
            ShortestMetres = 1.5, TallestMetres = 2.7, NarrowestMetres = 0.9, WidestMetres = 1.25
        };

        public static readonly MarginHabit Reedmace = new MarginHabit
        {
            Plant = MarginPlant.Reedmace, TuftsPerMetre = 3.2, FromTheWaterMetres = 0.09, BandMetres = 0.5,
            ShortestMetres = 1.5, TallestMetres = 2.2, NarrowestMetres = 0.8, WidestMetres = 1.05
        };

        public static readonly MarginHabit Sedge = new MarginHabit
        {
            Plant = MarginPlant.Sedge, TuftsPerMetre = 1.7, FromTheWaterMetres = 0.08, BandMetres = 0.4,
            ShortestMetres = 0.55, TallestMetres = 1.0, NarrowestMetres = 0.9, WidestMetres = 1.3
        };

        public static readonly IReadOnlyList<MarginHabit> All = new[] { Reed, Reedmace, Sedge };
        public static readonly IReadOnlyList<MarginHabit> OfABrook = new[] { Sedge };
    }
}
