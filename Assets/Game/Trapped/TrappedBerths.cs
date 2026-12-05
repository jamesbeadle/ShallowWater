using System.Collections.Generic;
using ShallowWater.Game.Pound;

namespace ShallowWater.Game.Trapped
{
    public static class TrappedBerths
    {
        public static readonly IReadOnlyList<Berth> All = new[]
        {
            new Berth(Landmark.HuddlesfordJunction, 74, Berth.HeadedNorth, BoatOwner.NumberOne, Stove.Lit),
            new Berth(Landmark.HuddlesfordJunction, 110, Berth.HeadedNorth, BoatOwner.Company, Stove.Cold),
            new Berth(Landmark.HuddlesfordJunction, 1166, Berth.HeadedSouth, BoatOwner.Company, Stove.Lit),
            new Berth(Landmark.HopwasBridge, -45, Berth.HeadedSouth, BoatOwner.NumberOne, Stove.Lit),
            new Berth(Landmark.HopwasBridge, 62, Berth.HeadedNorth, BoatOwner.Company, Stove.Lit),
            new Berth(Landmark.HopwasBridge, 98, Berth.HeadedSouth, BoatOwner.NumberOne, Stove.Lit),
            new Berth(Landmark.FazeleyJunction, -216, Berth.HeadedSouth, BoatOwner.Company, Stove.Lit),
            new Berth(Landmark.FazeleyJunction, -180, Berth.HeadedSouth, BoatOwner.Company, Stove.Cold),
            new Berth(Landmark.FazeleyJunction, -144, Berth.HeadedNorth, BoatOwner.NumberOne, Stove.Lit),
            new Berth(Landmark.FazeleyJunction, -108, Berth.HeadedSouth, BoatOwner.Company, Stove.Cold),
            new Berth(Landmark.GlascoteLocks, -108, Berth.HeadedSouth, BoatOwner.NumberOne, Stove.Lit),
            new Berth(Landmark.GlascoteLocks, -72, Berth.HeadedSouth, BoatOwner.Company, Stove.Lit),
        };
    }
}
