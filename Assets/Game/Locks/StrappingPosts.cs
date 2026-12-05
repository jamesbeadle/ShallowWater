using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Locks
{
    public static class StrappingPosts
    {
        private const double FromTheCentreMetres = 1.95;
        private const double BelowTheBottomGatesMetres = 0.6;
        private const double InsideTheBottomGatesMetres = 3.4;
        private const double BelowTheTopGateMetres = 21.2;
        private const int Sides = 10;
        private static readonly double[] AheadMetres = { BelowTheBottomGatesMetres, InsideTheBottomGatesMetres, BelowTheTopGateMetres };
        private static readonly ProfilePoint[] RopeWorn =
        {
            new ProfilePoint(0.1, 0), new ProfilePoint(0.105, 0.3), new ProfilePoint(0.082, 0.43), new ProfilePoint(0.105, 0.56),
            new ProfilePoint(0.1, 0.7), new ProfilePoint(0.06, 0.76), new ProfilePoint(0, 0.78),
        };

        public static void Stand(SurfaceShapes surfaces, CutFrame cut)
        {
            var side = Lockside.Towpath;
            foreach (var ahead in AheadMetres)
            {
                var foot = cut.At(ahead, side.At(FromTheCentreMetres), LockMeasures.PavingMetres);
                surfaces.Add(Surface.Timber, Lathe.Turned(foot, RopeWorn, Sides));
            }
        }
    }
}
