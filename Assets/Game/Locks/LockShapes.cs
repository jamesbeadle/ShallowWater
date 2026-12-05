using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Locks
{
    public static class LockShapes
    {
        private const double AtTheTail = 0;

        public static SurfaceShapes Of(CanalPound pound)
        {
            var cut = CutFrame.Across(pound, pound.LockGatesAlong);
            var surfaces = new SurfaceShapes();
            foreach (var side in Lockside.Both) Raise(surfaces, cut, side);
            WingWall.Rake(surfaces, cut, Lockside.Offside, WingWall.AtTheTailMetres);
            TowpathRamp.Climb(surfaces, pound);
            LockChamber.Fill(surfaces, cut);
            BottomGates.Shut(surfaces, cut);
            TopGate.Shut(surfaces, cut);
            StrappingPosts.Stand(surfaces, cut);
            return surfaces;
        }

        public static IEnumerable<GroundRing> Footings(CanalPound pound)
        {
            var cut = CutFrame.Across(pound, pound.LockGatesAlong);
            var towpath = Lockside.Towpath;
            var offside = Lockside.Offside;
            var across = new Span(towpath.At(towpath.BatterFootMetres), offside.At(offside.BatterFootMetres));
            var terrace = cut.Oblong(new Span(AtTheTail, LockMeasures.LengthMetres), across);
            return TowpathRamp.Footings(pound).Append(terrace);
        }

        private static void Raise(SurfaceShapes surfaces, CutFrame cut, Lockside side)
        {
            LockWalls.Raise(surfaces, cut, side);
            LockBatter.Slope(surfaces, cut, side);
            WingWall.Rake(surfaces, cut, side, WingWall.AtTheHeadMetres);
        }
    }
}
