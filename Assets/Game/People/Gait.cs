using ShallowWater.Game.Walking;

namespace ShallowWater.Game.People
{
    public static class Gait
    {
        public static double CyclesPerSecond(double speedMetresPerSecond)
        {
            var rhythm = GaitRhythm.At(speedMetresPerSecond);
            return rhythm.CyclesPerSecond;
        }

        public static FigurePose At(double cycleShare, Travel travel, double seconds)
        {
            var rhythm = GaitRhythm.At(travel.SpeedMetresPerSecond);
            var lean = Turning.LeanRadians(travel.TurnRadiansPerSecond, travel.SpeedMetresPerSecond);
            var grade = Carriage.FootedGrade(travel);
            var left = Stance.LeftFoot.Blend(FootPath.At(cycleShare, rhythm, FigureSide.Left), rhythm.Going).OnSlope(grade);
            var right = Stance.RightFoot.Blend(FootPath.At(cycleShare + Walking.HalfACycle, rhythm, FigureSide.Right), rhythm.Going).OnSlope(grade);
            var walking = Walking.Body(cycleShare, rhythm, lean, left, right);
            var standing = Stance.Body(seconds);
            var body = Carriage.On(standing.Blend(walking, rhythm.Going), travel, seconds);
            return Skirts.Following(Legs.Planted(body, left, right));
        }
    }
}
