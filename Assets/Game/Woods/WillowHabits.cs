namespace ShallowWater.Game.Woods
{
    public static class WillowHabits
    {
        public static readonly Habit Crack = new Habit
        {
            Species = TreeSpecies.Willow, HeightMetres = 17, TrunkRadiusMetres = 0.5, TrunkShare = 0.22, LeanRadians = 0.45, FlareShare = 0.4,
            Trunk = new BranchLevel { Segments = 6, Kink = 0.08, Rise = 0, TipShare = 0.85 },
            ForkLimbs = 3, ForkAngleDegrees = 34, ForkLengthShare = 0.5, Outline = CrownOutline.Dome,
            Levels = new[]
            {
                new BranchLevel
                {
                    Count = 2, FromShare = 0.5, AngleDegrees = 55, AngleSpreadDegrees = 12, LengthShare = 1.4,
                    RadiusShare = 0.5, Rise = 0.05, Kink = 0.3, Segments = 7
                },
                new BranchLevel
                {
                    Count = 7, FromShare = 0.2, AngleDegrees = 48, AngleSpreadDegrees = 15, LengthShare = 0.5,
                    RadiusShare = 0.42, Rise = 0, Kink = 0.3, Segments = 4
                },
                new BranchLevel
                {
                    Count = 4, FromShare = 0.25, AngleDegrees = 35, AngleSpreadDegrees = 15, LengthShare = 0.5,
                    RadiusShare = 0.5, Rise = -0.25, Kink = 0.2, Segments = 3
                }
            },
            ClumpSpacingMetres = 0.7, ClumpSizeMetres = 1.5
        };

        public static readonly Habit Pollard = new Habit
        {
            Species = TreeSpecies.Willow, IsPollarded = true, HeightMetres = 7.5, TrunkRadiusMetres = 0.4, TrunkShare = 0.33,
            LeanRadians = 0.14, FlareShare = 0.35,
            Trunk = new BranchLevel { Segments = 4, Kink = 0.04, Rise = 0, TipShare = 1.15 },
            ForkLimbs = 11, ForkAngleDegrees = 30, ForkLengthShare = 0.62, ForkRadiusShare = 0.11, Outline = CrownOutline.Dome,
            Levels = new[]
            {
                new BranchLevel
                {
                    Count = 5, FromShare = 0.85, AngleDegrees = 55, AngleSpreadDegrees = 12, LengthShare = 1.6,
                    RadiusShare = 0.11, Rise = 0.08, Kink = 0.08, Segments = 6, TipShare = 0.25
                },
                new BranchLevel
                {
                    Count = 7, FromShare = 0.3, AngleDegrees = 30, AngleSpreadDegrees = 12, LengthShare = 0.3,
                    RadiusShare = 0.5, Rise = -0.05, Kink = 0.15, Segments = 3
                }
            },
            ClumpSpacingMetres = 0.5, ClumpSizeMetres = 1.0
        };
    }
}
