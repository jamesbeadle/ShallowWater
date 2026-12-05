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

        private readonly MooredBoat boat;
        private readonly RopeMesh bow;
        private readonly RopeMesh stern;
        private readonly SurfaceBeneath beneath;

        public TrappedLines(Transform ashore, SurfaceBeneath surfaceBeneath, MooredBoat mooredBoat)
        {
            boat = mooredBoat;
            beneath = surfaceBeneath;
            bow = new RopeMesh(BowLineName, ashore);
            stern = new RopeMesh(SternLineName, ashore);
        }

        public void Lay()
        {
            var hull = boat.Hull;
            var lines = boat.Lines;
            var sternLine = lines.Stern;
            bow.Lay(MooringLineShape.MadeFast(BoatLineEnds.Bow(hull), lines.Bow, beneath));
            stern.Lay(MooringLineShape.MadeFast(BoatLineEnds.Stern(hull, boat.Form, sternLine.Anchor), sternLine, beneath));
        }
    }
}
