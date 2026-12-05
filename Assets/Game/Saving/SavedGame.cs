using System;
using ShallowWater.Game.Day;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Missions;

namespace ShallowWater.Game.Saving
{
    public sealed class SavedGame
    {
        public SavedGame(GroundPoint boatPosition, double boatBearing, TimeOfDay time, string place, DateTime savedAt, bool isAutosave, FarmJobProgress farmJob)
        {
            BoatPosition = boatPosition;
            BoatBearing = boatBearing;
            Time = time;
            Place = place;
            SavedAt = savedAt;
            IsAutosave = isAutosave;
            FarmJobProgress = farmJob;
        }

        public GroundPoint BoatPosition { get; }
        public double BoatBearing { get; }
        public TimeOfDay Time { get; }
        public string Place { get; }
        public DateTime SavedAt { get; }
        public bool IsAutosave { get; }
        public FarmJobProgress FarmJobProgress { get; }
        public string Whereabouts => $"{Time}, {Place}";
    }
}
