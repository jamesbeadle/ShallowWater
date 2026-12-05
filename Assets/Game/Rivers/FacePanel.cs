using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class FacePanel
    {
        public static void Add(Shape shape, WallFace face, params (double along, double up)[] corners)
        {
            var places = corners.Select(corner => new SurfacePlace(corner.along, corner.up)).ToArray();
            Add(shape, face, corners, places);
        }

        public static void Add(Shape shape, WallFace face, (double along, double up)[] corners, SurfacePlace[] places)
        {
            var points = corners.Select(corner => face.Point(corner.along, corner.up)).ToArray();
            var viewer = face.SeenFrom(corners.Average(corner => corner.along), corners.Average(corner => corner.up));
            Facet.Add(shape, points, places, viewer);
        }
    }
}
