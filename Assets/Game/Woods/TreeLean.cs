using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Woods
{
    public static class TreeLean
    {
        private static readonly Dictionary<int, double> Bearings = new Dictionary<int, double>();

        public static double BearingOf(int form)
        {
            var isKnown = Bearings.TryGetValue(form, out var bearing);
            if (isKnown) return bearing;
            bearing = BearingOf(TreeForms.All[form]);
            Bearings[form] = bearing;
            return bearing;
        }

        private static double BearingOf(TreeForm form)
        {
            var trunk = TreeGrowth.Grown(form.Habit, form.Seed).First();
            var path = trunk.Path;
            var lean = Offset.Between(path.First(), path.Last());
            var overTheGround = new GroundPoint(lean.Eastward, lean.Northward);
            return overTheGround.Bearing;
        }
    }
}
