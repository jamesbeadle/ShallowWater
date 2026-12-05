using System;
using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.People
{
    public static class Drape
    {
        private const double TuckedUnderMetres = 0.002;
        private const int EdgePoints = 2;

        public static Shape Over(BodyForm form, IReadOnlyList<DrapeRow> rows, double proudMetres, int columns)
        {
            var patch = new Shape();
            var pointsPerRing = columns + 1 + EdgePoints;
            var rings = rows.Count + EdgePoints;
            for (var ring = 0; ring < rings; ring++) AddRing(patch, form, rows, ring, new DrapeWeave(proudMetres, columns));
            for (var ring = 0; ring + 1 < rings; ring++) JoinRings(patch, ring * pointsPerRing, pointsPerRing);
            return patch;
        }

        private static void AddRing(Shape patch, BodyForm form, IReadOnlyList<DrapeRow> rows, int ring, DrapeWeave weave)
        {
            var row = rows[Math.Clamp(ring - 1, 0, rows.Count - 1)];
            var isAnEdgeRing = ring == 0 || ring == rows.Count + 1;
            for (var point = 0; point <= weave.Columns + EdgePoints; point++)
            {
                var column = Math.Clamp(point - 1, 0, weave.Columns);
                var isOnTheEdge = isAnEdgeRing || point == 0 || point == weave.Columns + EdgePoints;
                var around = row.AroundAt((double)column / weave.Columns);
                var radius = form.RadiusAt(row.HeightMetres, around) + (isOnTheEdge ? -TuckedUnderMetres : weave.ProudMetres);
                var place = new WorldPoint(radius * Math.Cos(around), row.HeightMetres, radius * Math.Sin(around));
                patch.Add(place, new SurfacePlace(around * radius, row.HeightMetres));
            }
        }

        private static void JoinRings(Shape patch, int firstOfTheRing, int pointsPerRing)
        {
            for (var point = 0; point + 1 < pointsPerRing; point++)
            {
                var here = firstOfTheRing + point;
                patch.AddQuad(here, here + 1, here + pointsPerRing, here + 1 + pointsPerRing);
            }
        }
    }
}
