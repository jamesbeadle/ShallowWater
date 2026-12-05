using System.Collections.Generic;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class MooringUp
    {
        public static IEnumerable<MooredBoat> At(BerthSlot slot, Berth berth, CanalPound pound, double slackMetres)
        {
            var hull = Lying.Against(slot, pound);
            var outside = Lying.Abreast(hull, slot.WaterSide);
            var craft = berth.Craft;
            var bowPost = MooringPosts.OnABollard(Bollards.CentreAt(pound, slot.BowBollardAlong));
            var sternPost = MooringPosts.OnABollard(Bollards.CentreAt(pound, slot.SternBollardAlong));
            var bowLine = Eased(BoatLineEnds.Bow(hull), bowPost, slackMetres);
            var sternLine = Eased(BoatLineEnds.Stern(hull, craft.Form, sternPost.Place), sternPost, slackMetres);
            var surge = new BerthSurge(slackMetres, berth.HasAButtyAbreast ? outside : hull);
            var inside = MooredBoat.Ashore(hull, craft, new MooredLines(bowLine, sternLine, slot.WaterSide), surge);
            yield return inside;
            if (berth.HasAButtyAbreast) yield return MooredBoat.Abreast(outside, berth.Butty, inside);
        }

        private static LaidLine Eased(LineEnd onTheBoat, MooringPost post, double slackMetres)
        {
            var takenUp = LaidLine.TakenUpBetween(onTheBoat.Tie, post);
            return new LaidLine(post, takenUp.LengthMetres + slackMetres);
        }
    }
}
