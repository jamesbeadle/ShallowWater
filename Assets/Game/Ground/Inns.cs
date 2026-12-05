using System;
using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Houses;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Ground
{
    public static class Inns
    {
        private const double Half = 0.5;

        public static SurfaceShapes Raised(IEnumerable<InnSite> sites)
        {
            var surfaces = new SurfaceShapes();
            foreach (var site in sites)
            {
                var inn = Standing(site);
                RunShapes.Raise(surfaces, inn);
                InnSign.Hang(surfaces, inn.Plot, site.HangingBoard);
                InnNameBoard.Fix(surfaces, inn, site.NameBoard);
                if (site.HasYard) InnYard.Build(surfaces, inn);
            }
            return surfaces;
        }

        public static IEnumerable<GroundRing> Footings(IEnumerable<InnSite> sites)
        {
            foreach (var site in sites)
            {
                var inn = Standing(site);
                foreach (var footing in RunFootings.Of(inn)) yield return footing;
                if (!site.HasYard) continue;
                foreach (var footing in InnYard.Footings(inn)) yield return footing;
            }
        }

        private static Run Standing(InnSite site)
        {
            var plot = Row.Of(site.Footprint);
            var style = new InnHouse(site.Look);
            var random = new Random(RowSeed.Of(plot));
            var frontage = Math.Min(plot.LengthMetres, style.FrontageMetres(random));
            var layout = new RunLayout(style, 0, new List<double> { frontage }, false);
            var offset = (plot.LengthMetres - frontage) * Half;
            return RunBuilding.Built(plot, new List<RunLayout> { layout }, offset, random).Single();
        }
    }
}
