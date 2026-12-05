using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public static class DeckShapes
    {
        private static readonly double[] Flanks = { DeckStation.LeftFlank, DeckStation.RightFlank };

        public static void Lay(SurfaceShapes surfaces, BridgeSite site, DeckLine deck)
        {
            surfaces.Add(site.Carriageway, Swept(deck.Stations, station => station.Carriageway));
            foreach (var side in DeckLine.Sides)
            {
                var ramp = deck.Beyond(side, BridgeForm.PiersStandMetres);
                foreach (var flank in Flanks) Bank(surfaces, deck, ramp, side, flank);
            }
        }

        private static void Bank(SurfaceShapes surfaces, DeckLine deck, IReadOnlyList<DeckStation> ramp, double side, double flank)
        {
            surfaces.Add(Surface.Grass, Swept(ramp, station => station.Verge(flank)));
            surfaces.Add(Surface.Bank, Swept(ramp, station => station.Batter(flank)));
            surfaces.Add(Surface.Bank, EmbankmentEnd.Around(deck.AtThePier(side), side, flank));
        }

        private static Shape Swept(IReadOnlyList<DeckStation> stations, System.Func<DeckStation, IReadOnlyList<WorldPoint>> section)
        {
            return Sweep.Lengthways(stations.Select(section).ToList());
        }
    }
}
