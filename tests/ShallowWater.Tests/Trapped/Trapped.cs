using System;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Trapped;

namespace ShallowWater.Tests
{
    public static class Trapped
    {
        public const double SlackMetres = 0.2;
        public const double AheadMetres = 150;
        private const double ToPortMetres = 4.65;
        private const double LineMetres = 4.5;
        private const double AtTheLandmark = 0;

        private static readonly Berth BesideTheLine = new Berth(Landmark.HopwasBridge, AtTheLandmark, Berth.HeadedNorth, BoatOwner.NumberOne, Stove.Lit);
        public static readonly GroundPoint Place = new GroundPoint(-ToPortMetres, AheadMetres);

        public static MooredBoat BesideHerCourse()
        {
            var hull = new BoatMotion(Place, Sparrow.HeadingNorth);
            var bowPost = Place + BoatSides.Ahead * BerthSlot.LineLeadMetres;
            var sternPost = Place + BoatSides.Astern * BerthSlot.LineLeadMetres;
            var lines = new MooredLines(Posts.LineTo(bowPost, LineMetres), Posts.LineTo(sternPost, LineMetres), SlackMetres);
            return new MooredBoat(hull, BesideTheLine, BoatSides.Starboard, lines);
        }

        public static double FarthestRangedBy(MooredBoat moored, ThrottleNotch notch, double seconds)
        {
            var passing = Sparrow.Lying();
            var farthest = 0.0;
            Ticks.For(seconds, step =>
            {
                passing.Advance(step, notch, Sparrow.RudderAmidships, BoatForces.None);
                moored.Range(step, passing);
                farthest = Math.Max(farthest, Math.Abs(moored.RangedMetres));
            });
            return farthest;
        }
    }
}
