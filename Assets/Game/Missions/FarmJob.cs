using System.Collections.Generic;
using ShallowWater.Game.Wildlife;

namespace ShallowWater.Game.Missions
{
    public sealed class FarmJob
    {
        private const string CullHeading = "Rooks and rats: ";
        private const string AllDown = "All of them. Tell the farmer.";

        private static readonly Dictionary<FarmJobStage, FarmJobStage> WhatASpeechBrings = new Dictionary<FarmJobStage, FarmJobStage>
        {
            { FarmJobStage.NotYetAsked, FarmJobStage.Culling },
            { FarmJobStage.Cleared, FarmJobStage.Paid }
        };

        private readonly Flock flock;

        public FarmJob(Flock flock) : this(flock, FarmJobStage.NotYetAsked)
        {
        }

        private FarmJob(Flock flock, FarmJobStage stage)
        {
            this.flock = flock;
            Stage = stage;
            var shotPlaces = flock.ShotPlaces;
            Cull = new Cull(flock.Count, shotPlaces.Count);
        }

        public FarmJobStage Stage { get; private set; }
        public Cull Cull { get; }
        public FarmJobProgress Progress => new FarmJobProgress(Stage, flock.ShotPlaces);
        public Lead Lead => PubLeads.HollandAtTheThreeTuns;
        public bool HasTheLead => Stage == FarmJobStage.Paid;
        public bool IsCulling => Stage == FarmJobStage.Culling;
        public bool HasBegun => Stage != FarmJobStage.NotYetAsked;

        public string Words
        {
            get
            {
                if (IsCulling) return CullHeading + Cull.Words;
                if (Stage == FarmJobStage.Cleared) return AllDown;
                return HasTheLead ? Lead.Words : string.Empty;
            }
        }

        public static FarmJob Resumed(Flock flock, FarmJobProgress progress)
        {
            flock.Kill(progress.ShotPlaces);
            return new FarmJob(flock, progress.Stage);
        }

        public IReadOnlyList<string> LinesNow()
        {
            return FarmerLines.For(Stage);
        }

        public void Spoken()
        {
            var isAStep = WhatASpeechBrings.TryGetValue(Stage, out var next);
            if (isAStep) Stage = next;
            Settle();
        }

        public void Killed(Quarry struck)
        {
            var isOneOfThem = flock.Has(struck);
            if (!isOneOfThem) return;
            Cull.Record();
            Settle();
        }

        private void Settle()
        {
            var isTheLastOne = IsCulling && Cull.IsComplete;
            if (isTheLastOne) Stage = FarmJobStage.Cleared;
        }
    }
}
