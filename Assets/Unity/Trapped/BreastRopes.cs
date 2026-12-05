using ShallowWater.Game.Trapped;
using ShallowWater.Unity.World;
using UnityEngine;

namespace ShallowWater.Unity.Trapped
{
    public sealed class BreastRopes
    {
        private const string BowRopeName = "Breast rope at the fore end";
        private const string SternRopeName = "Breast rope at the stern";

        private readonly MooredBoat outside;
        private readonly RopeMesh bow;
        private readonly RopeMesh stern;

        public BreastRopes(Transform ashore, MooredBoat outsideBoat)
        {
            outside = outsideBoat;
            bow = new RopeMesh(BowRopeName, ashore);
            stern = new RopeMesh(SternRopeName, ashore);
        }

        public void Lay()
        {
            bow.Lay(BreastLines.AtTheBow(outside));
            stern.Lay(BreastLines.AtTheStern(outside));
        }
    }
}
