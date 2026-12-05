using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class SectionSweep
    {
        private const int PointsPerStation = 2;
        private const double LeftBank = -1;
        private const double RightBank = 1;

        public static Shape Band(IReadOnlyList<Station> stations, IReadOnlyList<BandEdge[]> sections, int band)
        {
            var shape = new Shape();
            for (var index = 0; index < stations.Count; index++)
            {
                var left = sections[index][band];
                var right = sections[index][band + 1];
                AddStation(shape, stations[index], left, right, new[] { left.Offset, right.Offset });
            }
            Join(shape, sections, band);
            return shape;
        }

        public static Shape Water(IReadOnlyList<Station> stations, IReadOnlyList<BandEdge[]> sections, int band)
        {
            var shape = new Shape();
            for (var index = 0; index < stations.Count; index++)
            {
                AddStation(shape, stations[index], sections[index][band], sections[index][band + 1], new[] { LeftBank, RightBank });
            }
            Join(shape, sections, band);
            return shape;
        }

        public static Shape Lid(IReadOnlyList<Station> stations, IReadOnlyList<BandEdge[]> sections)
        {
            var shape = new Shape();
            for (var index = 0; index < stations.Count; index++)
            {
                var left = new BandEdge(sections[index][RiverSection.LeftBankTop].Offset, RiverHeights.OpeningInTheGroundMetres);
                var right = new BandEdge(sections[index][RiverSection.RightBankTop].Offset, RiverHeights.OpeningInTheGroundMetres);
                AddStation(shape, stations[index], left, right, new[] { left.Offset, right.Offset });
            }
            for (var index = 0; index + 1 < stations.Count; index++) AddQuadFrom(shape, index);
            return shape;
        }

        private static void AddStation(Shape shape, Station station, BandEdge left, BandEdge right, double[] across)
        {
            shape.Add(left.Beside(station.Centre, station.Spread), new SurfacePlace(station.Along, across[0]));
            shape.Add(right.Beside(station.Centre, station.Spread), new SurfacePlace(station.Along, across[1]));
        }

        private static void Join(Shape shape, IReadOnlyList<BandEdge[]> sections, int band)
        {
            for (var index = 0; index + 1 < sections.Count; index++)
            {
                var hasWidth = HasWidth(sections[index], band) || HasWidth(sections[index + 1], band);
                if (hasWidth) AddQuadFrom(shape, index);
            }
        }

        private static bool HasWidth(BandEdge[] section, int band)
        {
            return section[band].Offset != section[band + 1].Offset;
        }

        private static void AddQuadFrom(Shape shape, int station)
        {
            var nearLeft = station * PointsPerStation;
            shape.AddQuad(nearLeft, nearLeft + 1, nearLeft + PointsPerStation, nearLeft + PointsPerStation + 1);
        }
    }
}
