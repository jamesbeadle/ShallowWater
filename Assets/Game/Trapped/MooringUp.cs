using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Pound;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class MooringUp
    {
        public static MooredBoat At(BerthSlot slot, Berth berth, CanalPound pound, double slackMetres)
        {
            var hull = Lying.Against(slot, pound);
            var bowPost = MooringPosts.OnABollard(Bollards.CentreAt(pound, slot.BowBollardAlong));
            var sternPost = MooringPosts.OnABollard(Bollards.CentreAt(pound, slot.SternBollardAlong));
            var bowLine = Eased(MooringLine.Bow, hull, bowPost, slackMetres);
            var sternLine = Eased(MooringLine.Stern, hull, sternPost, slackMetres);
            return new MooredBoat(hull, berth, slot.WaterSide, new MooredLines(bowLine, sternLine, slackMetres));
        }

        private static LaidLine Eased(MooringLine line, BoatMotion hull, MooringPost post, double slackMetres)
        {
            var onTheBoat = LineEnds.OnTheBoat(line, hull, post.Place);
            var takenUp = LaidLine.TakenUpBetween(onTheBoat.Tie, post);
            return new LaidLine(post, takenUp.LengthMetres + slackMetres);
        }
    }
}
