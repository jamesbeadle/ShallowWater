using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Houses
{
    public static class InnYard
    {
        private const double YardDepthMetres = 8.0;
        private const double WallHeightMetres = 2.0;
        private const double WallThicknessMetres = 0.23;
        private const double GatewayMetres = 3.2;
        private const double Half = 0.5;
        private static readonly HouseStyle Stables = new StableRange();

        public static void Build(SurfaceShapes surfaces, Run inn)
        {
            var range = RangeBehind(inn);
            RunWalls.Raise(surfaces, range);
            GabledRoof.Lay(surfaces, range);
            foreach (var wall in WallsOf(inn)) surfaces.AddBlock(Surface.Brickwork, wall, inn.FootMetres, inn.FootMetres + WallHeightMetres);
        }

        public static IEnumerable<GroundRing> Footings(Run inn)
        {
            var range = RangeBehind(inn);
            var plot = range.Plot;
            yield return plot.Oblong(plot.LengthMetres * Half, plot.DepthMetres * Half, plot.LengthMetres * Half, plot.DepthMetres * Half);
            foreach (var wall in WallsOf(inn)) yield return wall;
        }

        private static Run RangeBehind(Run inn)
        {
            var house = inn.Plot;
            var plot = house.Part(0, house.DepthMetres + YardDepthMetres, house.LengthMetres, Stables.DepthMetres);
            var innHouse = inn.Houses.First();
            var paintwork = innHouse.Paintwork;
            var stalls = new List<House> { new House(0, plot.LengthMetres, false, paintwork, new Extras(false, false, false)) };
            var finish = new Finish(StableRange.LowEavesMetres, Surface.Wall, Surface.RoofTiles, false);
            return new Run(plot, Stables, stalls, finish, new Neighbours(false, false));
        }

        private static IEnumerable<GroundRing> WallsOf(Run inn)
        {
            var house = inn.Plot;
            var back = house.DepthMetres;
            var inset = WallThicknessMetres * Half;
            yield return Wall(house, inset, back, back + YardDepthMetres);
            yield return Wall(house, house.LengthMetres - inset, back + GatewayMetres, back + YardDepthMetres);
        }

        private static GroundRing Wall(Plot house, double along, double backFrom, double backTo)
        {
            return house.Oblong(along, (backFrom + backTo) * Half, WallThicknessMetres * Half, (backTo - backFrom) * Half);
        }
    }
}
