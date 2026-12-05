using System.Collections.Generic;

namespace ShallowWater.Game.Shapes
{
    public static class Loft
    {
        public static Shape Over(IReadOnlyList<IReadOnlyList<WorldPoint>> rows, WorldPoint seenFrom)
        {
            var places = new List<IReadOnlyList<SurfacePlace>>();
            foreach (var row in rows) places.Add(PlacesOf(row));
            return Over(rows, places, seenFrom);
        }

        public static Shape Over(IReadOnlyList<IReadOnlyList<WorldPoint>> rows, IReadOnlyList<IReadOnlyList<SurfacePlace>> places, WorldPoint seenFrom)
        {
            var shape = new Shape();
            var width = rows[0].Count;
            for (var row = 0; row < rows.Count; row++) AddRow(shape, rows[row], places[row]);
            var firstCell = new[] { rows[0][0], rows[0][1], rows[1][1], rows[1][0] };
            var isSeenAsLaid = Facet.IsSeenFrom(firstCell, seenFrom);
            for (var row = 0; row + 1 < rows.Count; row++) JoinRows(shape, row * width, width, isSeenAsLaid);
            return shape;
        }

        private static IReadOnlyList<SurfacePlace> PlacesOf(IReadOnlyList<WorldPoint> row)
        {
            var places = new SurfacePlace[row.Count];
            for (var index = 0; index < row.Count; index++) places[index] = new SurfacePlace(row[index].North, row[index].Height);
            return places;
        }

        private static void AddRow(Shape shape, IReadOnlyList<WorldPoint> row, IReadOnlyList<SurfacePlace> places)
        {
            for (var index = 0; index < row.Count; index++) shape.Add(row[index], places[index]);
        }

        private static void JoinRows(Shape shape, int firstOfTheRow, int width, bool isSeenAsLaid)
        {
            for (var near = firstOfTheRow; near + 1 < firstOfTheRow + width; near++)
            {
                var far = near + width;
                if (isSeenAsLaid) shape.AddQuad(near, far, near + 1, far + 1);
                if (!isSeenAsLaid) shape.AddQuad(near, near + 1, far, far + 1);
            }
        }
    }
}
