using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class RiverShapes
    {
        private static readonly Surface[] Banks = { Surface.Grass, Surface.Bank, Surface.RiverShoal };

        public static SurfaceShapes Of(RiverSystem system)
        {
            var surfaces = new SurfaceShapes();
            foreach (var reach in system.Reaches) Add(surfaces, reach);
            return surfaces;
        }

        public static Shape OpeningOver(RiverSystem system)
        {
            var opening = new Shape();
            foreach (var reach in system.Reaches) opening.Append(SectionSweep.Lid(reach.Stations, SectionsOf(reach)));
            return opening;
        }

        private static void Add(SurfaceShapes surfaces, Reach reach)
        {
            var sections = SectionsOf(reach);
            var water = reach.Water;
            var waterBand = Banks.Length;
            var lastBand = waterBand + Banks.Length;
            for (var band = 0; band < Banks.Length; band++)
            {
                surfaces.Add(Banks[band], SectionSweep.Band(reach.Stations, sections, band));
                surfaces.Add(Banks[band], SectionSweep.Band(reach.Stations, sections, lastBand - band));
            }
            surfaces.Add(water.WaterSurface, SectionSweep.Water(reach.Stations, sections, waterBand));
            foreach (var mouth in reach.Mouths) Headwall.AddTo(surfaces, mouth);
        }

        private static List<BandEdge[]> SectionsOf(Reach reach)
        {
            return reach.Stations.Select(station => RiverSection.Across(reach.Water, station)).ToList();
        }
    }
}
