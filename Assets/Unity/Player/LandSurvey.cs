using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Locks;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Walking;
using ShallowWater.Unity.Map;
using ShallowWater.Unity.Margins;
using ShallowWater.Unity.World;

namespace ShallowWater.Unity.Player
{
    public static class LandSurvey
    {
        public static Land Of(Pound pound, Scenery scenery)
        {
            var water = new WaterLines();
            PoundWater.AddTo(water, pound);
            foreach (var canal in MapLines.ReadIfPresent(MapLayers.Canal)) water.Add(canal, PoundLimits.ChannelHalfWidthMetres);
            foreach (var river in RiversLayer.OnTheMap().Where(course => !course.IsABrook)) water.Add(river.Line, river.ReachMetres);
            var rivers = scenery.Rivers;
            rivers.BarTheBrooks(water);
            var obstacles = new Obstacles();
            obstacles.AddFootprints(Buildings.Footings(MapAreas.ReadIfPresent(MapLayers.Buildings)));
            obstacles.AddFootprints(Inns.Footings(InnSites.ReadIfPresent()));
            obstacles.AddFootprints(FarmsLayer.Footings());
            obstacles.AddTrunks(TreeTrunks.Standing(scenery.Trees));
            obstacles.AddFootprints(scenery.Footings);
            obstacles.AddFootprints(LockShapes.Footings(pound));
            obstacles.AddFootprints(BridgesLayer.Footings(pound));
            obstacles.AddHedges(scenery.Hedges);
            obstacles.AddHedges(MarginsLayer.Thickets(pound, scenery.Yard));
            var relief = new Relief(MapAreas.ReadIfPresent(MapLayers.Woods), MapAreas.ReadIfPresent(MapLayers.Villages), scenery.Floors);
            return new Land(pound, water, obstacles, relief);
        }
    }
}
