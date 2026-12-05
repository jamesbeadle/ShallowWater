using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class ReachStations
    {
        public static List<Station> Along(Watercourse water)
        {
            var line = water.Line;
            var tangents = line.Tangents();
            var distances = line.DistancesAlong();
            var bends = Meanders.BendsOf(line, water.WidthMetres);
            var stations = new List<Station>(line.Count);
            for (var index = 0; index < line.Count; index++)
            {
                var spread = Ribbon.MiterAt(line, tangents, index);
                stations.Add(new Station(line[index], spread, distances[index], bends[index], water.WaterMetres));
            }
            return stations;
        }
    }
}
