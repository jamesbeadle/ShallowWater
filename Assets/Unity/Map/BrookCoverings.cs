using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Unity.Map
{
    public static class BrookCoverings
    {
        private const double RailwayFormationHalfWidthMetres = LineBands.RailwayTrackWidthMetres;

        public static List<Covering> Over(Pound pound)
        {
            var coverings = new List<Covering> { new Covering(pound.Line, CanalSection.OuterReachMetres) };
            foreach (var canal in MapLines.ReadIfPresent(MapLayers.Canal)) coverings.Add(new Covering(canal, CanalSection.OuterReachMetres));
            foreach (var railway in MapLines.ReadIfPresent(MapLayers.Railway)) coverings.Add(new Covering(railway, RailwayFormationHalfWidthMetres));
            foreach (var road in RoadsLayer.OnTheMap()) coverings.Add(new Covering(road.Line, road.HalfWidthMetres + road.VergeWidthMetres));
            return coverings;
        }
    }
}
