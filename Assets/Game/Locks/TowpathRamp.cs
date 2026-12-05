using System.Collections.Generic;
using System.Linq;
using ShallowWater.Game.Boat;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;
using CanalPound = ShallowWater.Game.Pound.Pound;

namespace ShallowWater.Game.Locks
{
    public static class TowpathRamp
    {
        private const double LengthMetres = 16;
        private const double StationMetres = 2;
        private const double FootingMetres = 4;
        private const double StartsMetres = Heights.BankTopMetres + 0.03;
        private const double WallFootMetres = -1;
        private const double WaterEdgeMetres = PoundLimits.ChannelHalfWidthMetres - 0.06;
        private static readonly Surface[] Strips = { Surface.Grass, Surface.PavedTowpath, Surface.Coping, Surface.Brickwork };

        public static void Climb(SurfaceShapes surfaces, CanalPound pound)
        {
            var ramp = Of(pound);
            var alongs = ramp.Pieces(StationMetres).Select(piece => piece.From).Append(ramp.To);
            var stations = alongs.Select(along => Station(pound, along, (along - ramp.From) / ramp.Length)).ToList();
            for (var strip = 0; strip < Strips.Length; strip++) Lay(surfaces, stations, strip);
        }

        public static IEnumerable<GroundRing> Footings(CanalPound pound)
        {
            var side = Lockside.Towpath;
            var across = side.Across(PoundLimits.ChannelHalfWidthMetres, side.BatterFootMetres);
            return Of(pound).Pieces(FootingMetres).Select(piece => new GroundRing(new[]
            {
                Place(pound, piece.From, across.From), Place(pound, piece.To, across.From),
                Place(pound, piece.To, across.To), Place(pound, piece.From, across.To),
            }));
        }

        private static Span Of(CanalPound pound)
        {
            return new Span(pound.LockGatesAlong - LengthMetres, pound.LockGatesAlong);
        }

        private static void Lay(SurfaceShapes surfaces, List<WorldPoint[]> stations, int strip)
        {
            var edges = stations.Select(station => new[] { station[strip], station[strip + 1] }).ToList();
            surfaces.Add(Strips[strip], Sweep.Lengthways(edges));
        }

        private static WorldPoint[] Station(CanalPound pound, double along, double climbed)
        {
            var side = Lockside.Towpath;
            var height = StartsMetres + (LockMeasures.PavingMetres - StartsMetres) * climbed;
            var copingStarts = side.At(WaterEdgeMetres + LockMeasures.CopingWidthMetres);
            var waterEdge = side.At(WaterEdgeMetres);
            return new[]
            {
                Raised(pound, along, side.At(side.BatterFootFrom(height)), LockBatter.FootMetres),
                Raised(pound, along, side.At(side.EdgeMetres), height), Raised(pound, along, copingStarts, height),
                Raised(pound, along, waterEdge, height), Raised(pound, along, waterEdge, WallFootMetres),
            };
        }

        private static GroundPoint Place(CanalPound pound, double along, double across)
        {
            return pound.GroundPointAt(new WaterPosition(along, across));
        }

        private static WorldPoint Raised(CanalPound pound, double along, double across, double heightMetres)
        {
            var place = Place(pound, along, across);
            return new WorldPoint(place.East, heightMetres, place.North);
        }
    }
}
