using System.Collections.Generic;
using System.Linq;

namespace ShallowWater.Game.Shapes
{
    public static class Baulk
    {
        private const double Half = 0.5;
        private const double BeyondTheFace = 2;

        public static Shape Squared(WorldPoint from, WorldPoint to, Scantling section)
        {
            return Tapered(from, to, section, section);
        }

        public static Shape Tapered(WorldPoint from, WorldPoint to, Scantling atTheStart, Scantling atTheEnd)
        {
            var sideways = Offset.Between(from, to).Cross(Offset.Up).Normalised;
            var near = Corners(from, sideways, atTheStart);
            var far = Corners(to, sideways, atTheEnd);
            var heart = MiddleOf(near.Concat(far).ToList());
            var baulk = new Shape();
            for (int corner = 0, previous = near.Length - 1; corner < near.Length; previous = corner++)
            {
                AddFace(baulk, new[] { near[previous], near[corner], far[corner], far[previous] }, heart);
            }
            AddFace(baulk, near, heart);
            AddFace(baulk, far, heart);
            return baulk;
        }

        private static WorldPoint[] Corners(WorldPoint centre, Offset sideways, Scantling section)
        {
            var across = sideways * (section.WidthMetres * Half);
            var up = Offset.Up * (section.DepthMetres * Half);
            var down = up * -1;
            return new[] { (down - across).From(centre), (down + across).From(centre), (up + across).From(centre), (up - across).From(centre) };
        }

        private static void AddFace(Shape baulk, IReadOnlyList<WorldPoint> corners, WorldPoint heart)
        {
            var outwards = Offset.Between(heart, MiddleOf(corners)) * BeyondTheFace;
            Facet.Add(baulk, corners, outwards.From(heart));
        }

        private static WorldPoint MiddleOf(IReadOnlyList<WorldPoint> points)
        {
            return new WorldPoint(points.Average(point => point.East), points.Average(point => point.Height), points.Average(point => point.North));
        }
    }
}
