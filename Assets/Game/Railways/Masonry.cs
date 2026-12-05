using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class Masonry
    {
        private const double FarAboveMetres = 100;

        public static Shape Face(Railway railway, IReadOnlyList<TrackPoint> corners, TrackPoint seenFrom)
        {
            var places = corners.Select(corner => SurfacePlace.Unmarked).ToList();
            return Face(railway, corners, places, seenFrom);
        }

        public static Shape Face(Railway railway, IReadOnlyList<TrackPoint> corners, IReadOnlyList<SurfacePlace> places, TrackPoint seenFrom)
        {
            var face = new Shape();
            Facet.Add(face, corners.Select(railway.World).ToList(), places, railway.World(seenFrom));
            return face;
        }

        public static TrackPoint Above(TrackPoint point)
        {
            return new TrackPoint(point.Along, point.Across, point.HeightMetres + FarAboveMetres);
        }

        public static Shape Course(Railway railway, TrackPoint from, TrackPoint to, Scantling section)
        {
            return Baulk.Squared(railway.World(from), railway.World(to), section);
        }
    }
}
