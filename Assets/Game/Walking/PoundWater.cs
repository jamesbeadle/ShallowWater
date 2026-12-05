using System.Linq;
using ShallowWater.Game.Ground;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Walking
{
    public static class PoundWater
    {
        private const double StartMetres = 0;
        private const double LongestPieceThroughAHoleMetres = 1;

        public static void AddTo(WaterLines water, CanalPound pound)
        {
            var whole = new Span(StartMetres, pound.LengthMetres);
            var holes = pound.Necks.Select(neck => neck.Reach).ToList();
            foreach (var open in whole.Outside(holes)) water.Add(pound.LineAlong(open), pound.HalfWidth);
            foreach (var piece in holes.SelectMany(hole => hole.Pieces(LongestPieceThroughAHoleMetres)))
            {
                water.Add(pound.LineAlong(piece), pound.HalfWidthAt(piece.Middle));
            }
        }
    }
}
