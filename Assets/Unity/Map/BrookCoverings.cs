using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Railways;
using ShallowWater.Game.Rivers;

namespace ShallowWater.Unity.Map
{
    public static class BrookCoverings
    {
        public static List<Covering> Over(Pound pound)
        {
            var coverings = new List<Covering> { new Covering(pound.Line, CanalSection.OuterReachMetres) };
            foreach (var canal in MapLines.ReadIfPresent(MapLayers.Canal)) coverings.Add(new Covering(canal, CanalSection.OuterReachMetres));
            foreach (var railway in RailwayLayer.OnTheMap()) coverings.AddRange(RailwayCoverings.Over(railway));
            foreach (var road in RoadsLayer.OnTheMap()) coverings.Add(new Covering(road.Line, road.HalfWidthMetres + road.VergeWidthMetres));
            return coverings;
        }
    }
}
