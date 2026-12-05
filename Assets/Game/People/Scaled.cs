using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class Scaled
    {
        public static Shape Of(Shape shape, Offset scale)
        {
            return Reshaped(shape, point => new WorldPoint(point.East * scale.Eastward, point.Height * scale.Upward, point.North * scale.Northward));
        }

        public static Shape Moved(Shape shape, Offset by)
        {
            return Reshaped(shape, by.From);
        }

        public static Shape TippedForward(Shape shape, WorldPoint about, double radians)
        {
            return Reshaped(shape, point => Offset.Between(about, point).TurnedAbout(Offset.East, radians).From(about));
        }

        public static Shape InsideOut(Shape shape)
        {
            var lining = new Shape();
            var points = shape.Points;
            var places = shape.Places;
            for (var index = 0; index < shape.PointCount; index++) lining.Add(points[index], places[index]);
            var corners = shape.Triangles;
            for (var corner = 0; corner + 2 < corners.Count; corner += 3) lining.AddTriangle(corners[corner], corners[corner + 2], corners[corner + 1]);
            return lining;
        }

        private static Shape Reshaped(Shape shape, Func<WorldPoint, WorldPoint> placed)
        {
            var reshaped = new Shape();
            var points = shape.Points;
            var places = shape.Places;
            for (var index = 0; index < shape.PointCount; index++) reshaped.Add(placed(points[index]), places[index]);
            var corners = shape.Triangles;
            for (var corner = 0; corner + 2 < corners.Count; corner += 3) reshaped.AddTriangle(corners[corner], corners[corner + 1], corners[corner + 2]);
            return reshaped;
        }
    }
}
