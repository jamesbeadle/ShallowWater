using ShallowWater.Game.Trapped;
using ShallowWater.Unity.Looks;

namespace ShallowWater.Unity.Trapped
{
    public static class Liveries
    {
        private const float WorkedHard = 0.8f;
        private const float KeptProud = 0.55f;

        private static readonly Livery Company = new Livery(BoatPalette.CabinFrame, BoatPalette.CabinPanel, WorkedHard);

        private static readonly Livery[] NumberOnes =
        {
            new Livery(BoatPalette.NumberOneRed, BoatPalette.NumberOneBlue, KeptProud),
            new Livery(BoatPalette.NumberOneGreen, BoatPalette.NumberOneGrainedOak, KeptProud),
        };

        public static Livery Of(BoatOwner owner, int order)
        {
            var isTheCompanys = owner == BoatOwner.Company;
            return isTheCompanys ? Company : NumberOnes[order % NumberOnes.Length];
        }
    }
}
