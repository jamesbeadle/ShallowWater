namespace ShallowWater.Game.Woods
{
    public static class AlderHabits
    {
        private static readonly BranchLevel AlderTwigs = new BranchLevel
        {
            Count = 3, FromShare = 0.3, AngleDegrees = 40, AngleSpreadDegrees = 15, LengthShare = 0.5,
            RadiusShare = 0.5, Rise = 0, Kink = 0.2, Segments = 2
        };

        public static readonly Habit Waterside = new Habit
        {
            Species = TreeSpecies.Alder, HeightMetres = 14, TrunkRadiusMetres = 0.2, TrunkShare = 1, LeanRadians = 0.22, FlareShare = 0.55,
            Trunk = new BranchLevel { Segments = 12, Kink = 0.05, Rise = 0.02, TipShare = 0.12 },
            Outline = CrownOutline.Ovoid,
            Levels = new[]
            {
                new BranchLevel
                {
                    Count = 18, FromShare = 0.22, AngleDegrees = 62, AngleSpreadDegrees = 10, LengthShare = 0.26,
                    RadiusShare = 0.33, Rise = 0.02, Kink = 0.15, Segments = 5
                },
                new BranchLevel
                {
                    Count = 5, FromShare = 0.25, AngleDegrees = 45, AngleSpreadDegrees = 12, LengthShare = 0.45,
                    RadiusShare = 0.45, Rise = 0.03, Kink = 0.2, Segments = 3
                },
                AlderTwigs
            },
            ClumpSpacingMetres = 0.7, ClumpSizeMetres = 1.3
        };

        public static readonly Habit Stool = new Habit
        {
            Species = TreeSpecies.Alder, HeightMetres = 10, TrunkRadiusMetres = 0.3, TrunkShare = 0.05, LeanRadians = 0.05, FlareShare = 0.3,
            Trunk = new BranchLevel { Segments = 2, Kink = 0.02, Rise = 0, TipShare = 0.9 },
            ForkLimbs = 4, ForkAngleDegrees = 15, ForkLengthShare = 0.9, ForkRadiusShare = 0.4, Outline = CrownOutline.Dome,
            Levels = new[]
            {
                new BranchLevel
                {
                    Count = 1, FromShare = 0.4, AngleDegrees = 25, AngleSpreadDegrees = 8, LengthShare = 10,
                    RadiusShare = 0.35, Rise = 0.05, Kink = 0.1, Segments = 7, TipShare = 0.2
                },
                new BranchLevel
                {
                    Count = 9, FromShare = 0.3, AngleDegrees = 55, AngleSpreadDegrees = 12, LengthShare = 0.25,
                    RadiusShare = 0.4, Rise = 0.02, Kink = 0.2, Segments = 4
                },
                AlderTwigs
            },
            ClumpSpacingMetres = 0.7, ClumpSizeMetres = 1.3
        };
    }
}
