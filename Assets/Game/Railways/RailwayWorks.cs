using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Railways
{
    public sealed class RailwayWorks
    {
        private const double BridgedAboveMetres = 3;
        private const double Square = 0;

        private RailwayWorks(Railway railway, List<Arcade> arcades, List<Overbridge> overbridges)
        {
            Railway = railway;
            Arcades = arcades.OrderBy(arcade => arcade.StartsAlong).ToList();
            Overbridges = overbridges;
        }

        public Railway Railway { get; }
        public IReadOnlyList<Arcade> Arcades { get; }
        public IReadOnlyList<Overbridge> Overbridges { get; }

        public IEnumerable<Stretch> Earthworks
        {
            get
            {
                var from = new ArcadeEdge(0, Square);
                foreach (var arcade in Arcades)
                {
                    yield return new Stretch(from, arcade.From);
                    from = arcade.To;
                }
                yield return new Stretch(from, new ArcadeEdge(Railway.LengthMetres, Square));
            }
        }

        public static RailwayWorks Of(Railway railway, IEnumerable<Crosser> crossers, IEnumerable<Span> viaducts)
        {
            var crossings = CrossingFinder.Of(railway, crossers);
            var spanned = viaducts.ToList();
            var carriedOver = crossings.Where(crossing => railway.LevelAt(crossing.Along) >= BridgedAboveMetres).ToList();
            var onTheirOwn = carriedOver.Where(crossing => !spanned.Any(viaduct => viaduct.IsAround(crossing.Along)));
            var arcades = onTheirOwn.Select(Arcade.Bridging).ToList();
            var roadsCarriedOver = carriedOver.Where(crossing => crossing.IsARoad).ToList();
            arcades.AddRange(spanned.Select(viaduct => Viaduct.Spanning(viaduct, roadsCarriedOver.Where(road => viaduct.IsAround(road.Along)))));
            var passedUnder = crossings.Where(crossing => crossing.IsARoad && railway.LevelAt(crossing.Along) <= -BridgedAboveMetres);
            return new RailwayWorks(railway, arcades, passedUnder.Select(crossing => new Overbridge(crossing)).ToList());
        }
    }
}
