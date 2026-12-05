using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Walking;

namespace ShallowWater.Game.Margins
{
    public static class ReedThickets
    {
        public const double ThickEnoughShare = 0.3;
        private const double StepMetres = 2;
        private const double Halved = 2;

        public static IEnumerable<Hedge> Along(Bank offside)
        {
            var alongs = offside.WildAlongs(StepMetres, MarginPlanting.ClearOfCrossingsMetres);
            return alongs.Where(along => DepthAt(along) > 0).Select(along => Thicket(offside, along));
        }

        public static double DepthAt(double along)
        {
            var growth = MarginGrowth.At(along);
            return Math.Max(DepthOf(MarginHabits.Reed, growth.Reeds), DepthOf(MarginHabits.Reedmace, growth.Reedmace));
        }

        private static double DepthOf(MarginHabit habit, double share)
        {
            var isThick = share >= ThickEnoughShare;
            return isThick ? habit.FromTheWaterMetres + habit.BandMetres * share : 0;
        }

        private static Hedge Thicket(Bank offside, double along)
        {
            var middle = DepthAt(along) / Halved;
            var ends = new[] { along, along + StepMetres }.Select(end => offside.PointAt(end, middle).Place);
            return new Hedge(new GroundLine(ends), middle);
        }
    }
}
