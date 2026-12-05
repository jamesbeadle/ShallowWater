using System;
using System.IO;
using System.Linq;
using ShallowWater.Game.Missions;

namespace ShallowWater.Unity.Saving
{
    [Serializable]
    public sealed class FarmJobRecord
    {
        public string stage;
        public int[] shotPlaces;

        public static FarmJobRecord Of(FarmJobProgress progress)
        {
            var reached = progress.Stage;
            return new FarmJobRecord
            {
                stage = reached.ToString(),
                shotPlaces = progress.ShotPlaces.ToArray(),
            };
        }

        public FarmJobProgress Progress()
        {
            var isFromBeforeTheJobWasKept = string.IsNullOrEmpty(stage);
            if (isFromBeforeTheJobWasKept) return FarmJobProgress.NotBegun;
            var isAStage = Enum.TryParse(stage, out FarmJobStage reached) && Enum.IsDefined(typeof(FarmJobStage), reached);
            if (!isAStage) throw new InvalidDataException($"The farm job has no stage called {stage}.");
            return new FarmJobProgress(reached, shotPlaces ?? Array.Empty<int>());
        }
    }
}
