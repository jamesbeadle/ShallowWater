using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Farmyard;

namespace ShallowWater.Game.Missions
{
    public sealed class FarmJobProgress
    {
        private const int FirstPlace = 0;
        private const string ShotTwice = "A quarry can be shot only once.";

        public FarmJobProgress(FarmJobStage stage, IEnumerable<int> shotPlaces)
        {
            Stage = stage;
            ShotPlaces = shotPlaces.ToList();
            var isEachInTheFlock = ShotPlaces.All(IsInTheFlock);
            if (!isEachInTheFlock) throw new ArgumentException(PlacesAllowed);
            var isEachShotOnce = ShotPlaces.Distinct().Count() == ShotPlaces.Count;
            if (!isEachShotOnce) throw new ArgumentException(ShotTwice);
        }

        public static FarmJobProgress NotBegun => new FarmJobProgress(FarmJobStage.NotYetAsked, Enumerable.Empty<int>());
        public FarmJobStage Stage { get; }
        public IReadOnlyList<int> ShotPlaces { get; }
        private static string PlacesAllowed => $"Each shot quarry is one of the farm's {FarmyardStock.QuarryCount}, counted from {FirstPlace}.";

        private static bool IsInTheFlock(int place)
        {
            return place >= FirstPlace && place < FarmyardStock.QuarryCount;
        }
    }
}
