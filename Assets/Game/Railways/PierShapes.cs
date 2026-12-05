using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class PierShapes
    {
        private const double SeenFromMetres = 50;
        private const double TowardsTheArches = 1;

        public static void Raise(RailwayShapes shapes, Railway railway, Arcade arcade)
        {
            foreach (var side in Sides.Both)
            {
                foreach (var pier in arcade.Piers) Flank(shapes, railway, pier, side);
                shapes.Raised.Add(Surface.Brickwork, Wing(railway, arcade.From, side, TowardsTheArches));
                shapes.Raised.Add(Surface.Brickwork, Wing(railway, arcade.To, side, -TowardsTheArches));
            }
        }

        private static void Flank(RailwayShapes shapes, Railway railway, Stretch pier, double side)
        {
            var from = pier.From;
            var to = pier.To;
            var across = side * Arcade.HalfWidthMetres;
            var hasLength = to.AlongAt(across) > from.AlongAt(across);
            if (!hasLength) return;
            var ground = Heights.GroundMetres;
            var seenFrom = new TrackPoint(from.Along, side * SeenFromMetres, ground);
            var topAtTheStart = railway.CessMetresAt(from.Along);
            var topAtTheEnd = railway.CessMetresAt(to.Along);
            var standing = new[] { from.At(across, ground), to.At(across, ground), to.At(across, topAtTheEnd), from.At(across, topAtTheStart) };
            var foot = ArchwayShapes.FootingMetres;
            var footing = new[] { from.At(across, foot), to.At(across, foot), to.At(across, ground), from.At(across, ground) };
            shapes.Raised.Add(Surface.Brickwork, Masonry.Face(railway, standing, seenFrom));
            shapes.Sunk.Add(Surface.Brickwork, Masonry.Face(railway, footing, seenFrom));
        }

        private static Shape Wing(Railway railway, ArcadeEdge end, double side, double towardsTheArches)
        {
            var toe = side * TrackBed.ToeMetresFor(railway.LevelAt(end.Along));
            var across = side * Arcade.HalfWidthMetres;
            var top = railway.CessMetresAt(end.Along);
            var corners = new[] { end.At(across, Heights.GroundMetres), end.At(toe, Heights.GroundMetres), end.At(across, top) };
            var seenFrom = new TrackPoint(end.AlongAt(across) + towardsTheArches * SeenFromMetres, across, top);
            return Masonry.Face(railway, corners, seenFrom);
        }
    }
}
