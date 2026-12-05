using System.Collections.Generic;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class TrappedBerths
    {
        public static readonly IReadOnlyList<Berth> All = new[]
        {
            new Berth(Landmark.HuddlesfordJunction, 74, Berth.HeadedNorth, HorseBoat("PROVIDENCE", Stove.Lit)),
            new Berth(Landmark.HuddlesfordJunction, 110, Berth.HeadedNorth, Motor("LINNET", BoatOwner.Company, Stove.Cold)),
            new Berth(Landmark.HuddlesfordJunction, 1166, Berth.HeadedSouth, Motor("PEACOCK", BoatOwner.Company, Stove.Lit)),
            new Berth(Landmark.HopwasBridge, -45, Berth.HeadedSouth, Motor("ELIZABETH", BoatOwner.NumberOne, Stove.Lit)),
            new Berth(Landmark.HopwasBridge, 62, Berth.HeadedNorth, Motor("BREAM", BoatOwner.Company, Stove.Lit)),
            new Berth(Landmark.HopwasBridge, 98, Berth.HeadedSouth, HorseBoat("MAYFLOWER", Stove.Lit)),
            new Berth(Landmark.FazeleyJunction, -216, Berth.HeadedSouth, Motor("DORY", BoatOwner.Company, Stove.Lit)).WithAbreast(JosherButty("KILDARE", Stove.Lit)),
            new Berth(Landmark.FazeleyJunction, -180, Berth.HeadedSouth, Motor("SHAD", BoatOwner.Company, Stove.Cold)),
            new Berth(Landmark.FazeleyJunction, -144, Berth.HeadedNorth, Motor("FOUR SISTERS", BoatOwner.NumberOne, Stove.Lit)),
            new Berth(Landmark.FazeleyJunction, -108, Berth.HeadedSouth, Motor("LAMPREY", BoatOwner.Company, Stove.Cold)),
            new Berth(Landmark.GlascoteLocks, -108, Berth.HeadedSouth, HorseBoat("ROSE", Stove.Lit)),
            new Berth(Landmark.GlascoteLocks, -72, Berth.HeadedSouth, Motor("BEATTY", BoatOwner.CoalMerchant, Stove.Lit)),
        };

        private static Craft Motor(string name, BoatOwner owner, Stove stove)
        {
            return new Craft(name, BoatKind.Motor, owner, stove);
        }

        private static Craft HorseBoat(string name, Stove stove)
        {
            return new Craft(name, BoatKind.Butty, BoatOwner.NumberOne, stove);
        }

        private static Craft JosherButty(string name, Stove stove)
        {
            return new Craft(name, BoatKind.Butty, BoatOwner.Company, stove);
        }
    }
}
