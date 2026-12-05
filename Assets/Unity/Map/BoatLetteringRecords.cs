using System;

namespace ShallowWater.Unity.Map
{
    [Serializable]
    public sealed class BoatLetteringsRecord
    {
        public BoatLetteringRecord[] boats;
    }

    [Serializable]
    public sealed class BoatLetteringRecord
    {
        public string name;
        public PaintedBoardRecord lettering;
    }
}
