using System.Linq;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Boat
{
    public static class HullShapes
    {
        public const double PlateMetres = 0.04;

        public static void Build(SurfaceShapes surfaces, HullLines lines)
        {
            var stations = Hull.Stations(Hull.SternAlong, Hull.StemAlong);
            var sections = stations.Select(along => new HullSection(along, lines)).ToList();
            surfaces.Add(Surface.Hull, Sweep.Lengthways(sections.Select(section => section.PortSide).ToList()));
            surfaces.Add(Surface.Hull, Sweep.Lengthways(sections.Select(section => section.StarboardSide).ToList()));
            surfaces.Add(Surface.RubbingStrake, Sweep.Lengthways(sections.Select(section => section.PortCapping).ToList()));
            surfaces.Add(Surface.RubbingStrake, Sweep.Lengthways(sections.Select(section => section.StarboardCapping).ToList()));
            surfaces.Add(Surface.RubbingStrake, Sweep.Lengthways(sections.Select(section => section.PortInside).ToList()));
            surfaces.Add(Surface.RubbingStrake, Sweep.Lengthways(sections.Select(section => section.StarboardInside).ToList()));
            surfaces.Add(Surface.Deck, Sweep.Lengthways(sections.Select(section => section.DeckAcross).ToList()));
            var transom = new HullSection(Hull.SternAlong, lines);
            surfaces.Add(Surface.Hull, FacingPolygon.Towards(transom.EndOn, BoatSides.Astern));
            RubbingStrakes.Build(surfaces, lines);
        }
    }
}
