using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class Barrel
    {
        public static Shape Turned(Railway railway, IReadOnlyList<ArchPoint> soffit, double skew, TrackPoint within)
        {
            var left = -Arcade.HalfWidthMetres;
            var right = Arcade.HalfWidthMetres;
            var barrel = new Shape();
            for (var step = 0; step + 1 < soffit.Count; step++)
            {
                var from = soffit[step];
                var to = soffit[step + 1];
                var corners = new[] { Placed(from, left, skew), Placed(from, right, skew), Placed(to, right, skew), Placed(to, left, skew) };
                barrel.Append(Masonry.Face(railway, corners, within));
            }
            return barrel;
        }

        public static Shape Panel(Railway railway, IReadOnlyList<ArchPoint> outline, double across, double skew, TrackPoint seenFrom)
        {
            var corners = outline.Select(point => Placed(point, across, skew)).ToList();
            return Masonry.Face(railway, corners, seenFrom);
        }

        private static TrackPoint Placed(ArchPoint point, double across, double skew)
        {
            var square = new TrackPoint(point.Along, across, point.HeightMetres);
            return square.Skewed(skew);
        }
    }
}
