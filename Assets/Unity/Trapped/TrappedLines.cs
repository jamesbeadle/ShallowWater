using ShallowWater.Game.Boat;
using ShallowWater.Game.Mooring;
using ShallowWater.Game.Trapped;
using ShallowWater.Unity.World;
using UnityEngine;

namespace ShallowWater.Unity.Trapped
{
    public sealed class TrappedLines
    {
        private const string BowLineName = "Bow line";
        private const string SternLineName = "Stern line";

        private readonly RopeMesh bow;
        private readonly RopeMesh stern;
        private readonly SurfaceBeneath beneath;

        public TrappedLines(Transform ashore, SurfaceBeneath surfaceBeneath)
        {
            beneath = surfaceBeneath;
            bow = new RopeMesh(BowLineName, ashore);
            stern = new RopeMesh(SternLineName, ashore);
        }

        public void Lay(MooredBoat boat)
        {
            var hull = boat.Hull;
            var lines = boat.Lines;
            Lay(bow, MooringLine.Bow, hull, lines.Bow);
            Lay(stern, MooringLine.Stern, hull, lines.Stern);
        }

        private void Lay(RopeMesh rope, MooringLine line, BoatMotion hull, LaidLine laid)
        {
            var onTheBoat = LineEnds.OnTheBoat(line, hull, laid.Anchor);
            rope.Lay(MooringLineShape.MadeFast(onTheBoat, laid, beneath));
        }
    }
}
