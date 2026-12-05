using System.Linq;
using ShallowWater.Game.Rivers;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class Formation
    {
        private const double ShortestBayMetres = 0.01;

        public static void Lay(RailwayShapes shapes, Railway railway, Stretch stretch, TrackSection section)
        {
            if (!stretch.HasLength) return;
            var stations = stretch.Stations(railway.Distances).ToList();
            for (var station = 0; station + 1 < stations.Count; station++)
            {
                var isABay = stations[station + 1].Along - stations[station].Along > ShortestBayMetres;
                if (isABay) LayBay(shapes, railway, section, stations[station], stations[station + 1]);
            }
        }

        private static void LayBay(RailwayShapes shapes, Railway railway, TrackSection section, ArcadeEdge near, ArcadeEdge far)
        {
            var isSunk = railway.IsSunkBetween(near.Along, far.Along);
            var surfaces = isSunk ? shapes.Sunk : shapes.Raised;
            var nearEdges = section.EdgesAt(railway, near);
            var farEdges = section.EdgesAt(railway, far);
            for (var band = 0; band < section.BandCount; band++)
            {
                var corners = new[] { nearEdges[band], nearEdges[band + 1], farEdges[band + 1], farEdges[band] };
                var places = new[] { section.PlaceFrom(band, near.Along), section.PlaceTo(band, near.Along), section.PlaceTo(band, far.Along), section.PlaceFrom(band, far.Along) };
                surfaces.Add(section.SurfaceOf(band), Masonry.Face(railway, corners, places, Masonry.Above(nearEdges[band])));
            }
            var isOpenToTheSky = isSunk && section.HasSlopes;
            if (!isOpenToTheSky) return;
            var lid = Lid(railway, nearEdges, farEdges);
            shapes.OpeningInTheGround.Append(lid);
        }

        private static Shape Lid(Railway railway, TrackPoint[] near, TrackPoint[] far)
        {
            var lips = new[] { near.First(), near.Last(), far.Last(), far.First() };
            var corners = lips.Select(lip => new TrackPoint(lip.Along, lip.Across, RiverHeights.OpeningInTheGroundMetres)).ToArray();
            return Masonry.Face(railway, corners, Masonry.Above(corners[0]));
        }
    }
}
