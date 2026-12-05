using System.Collections.Generic;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Margins
{
    public static class MarginSurfaces
    {
        private static readonly Dictionary<MarginPlant, Surface> Surfaces = new Dictionary<MarginPlant, Surface>
        {
            { MarginPlant.Reed, Surface.Reeds }, { MarginPlant.Reedmace, Surface.Reedmace }, { MarginPlant.Sedge, Surface.Sedge },
            { MarginPlant.Rush, Surface.Rush }
        };

        public static Surface Of(MarginPlant plant)
        {
            return Surfaces[plant];
        }
    }
}
