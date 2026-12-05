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

        public static readonly MarginHabit GrazedSedge = new MarginHabit
        {
            Plant = MarginPlant.Sedge, TuftsPerMetre = 1.2, FromTheWaterMetres = 0.08, BandMetres = 0.3,
            ShortestMetres = 0.3, TallestMetres = 0.6, NarrowestMetres = 0.55, WidestMetres = 0.85
        };

        public static readonly MarginHabit Rush = new MarginHabit
        {
            Plant = MarginPlant.Rush, TuftsPerMetre = 1.5, FromTheWaterMetres = 0.1, BandMetres = 0.42,
            ShortestMetres = 0.4, TallestMetres = 0.75, NarrowestMetres = 0.5, WidestMetres = 0.75
        };

        public static readonly IReadOnlyList<MarginHabit> LeftToGrow = new[] { Reed, Reedmace, Sedge };
        public static readonly IReadOnlyList<MarginHabit> OfABrook = new[] { Sedge };
        public static readonly IReadOnlyList<MarginHabit> UnderTheTowingLine = new[] { GrazedSedge, Rush };
    }
}
