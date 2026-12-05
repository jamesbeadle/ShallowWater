using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class ArchwayShapes
    {
        public const double FootingMetres = -3;
        private const double SoffitBelowTheRailsMetres = 1;
        private const double SemicircularRiseShare = 0.5;
        private const double FlatRiseShare = 0;
        private const double RingDepthMetres = 0.45;
        private const double RingStandsProudMetres = 0.08;
        private const double GirderAboveTheCessMetres = Parapets.HeightMetres + Parapets.CopingDepthMetres + 0.05;
        private const double SeenFromMetres = 50;

        public static void Raise(RailwayShapes shapes, Railway railway, Archway archway)
        {
            var reach = archway.Reach;
            var crown = railway.RailMetresAt(reach.Middle) - SoffitBelowTheRailsMetres;
            var riseShare = archway.IsAGirderSpan ? FlatRiseShare : SemicircularRiseShare;
            var profile = ArchProfile.Turned(reach, crown, Heights.GroundMetres, riseShare);
            var within = new TrackPoint(reach.Middle, 0, Heights.GroundMetres);
            foreach (var jamb in new[] { archway.From, archway.To })
            {
                shapes.Raised.Add(Surface.Brickwork, Jamb(railway, jamb, new Rise(Heights.GroundMetres, profile.SpringMetres), within));
                shapes.Sunk.Add(Surface.Brickwork, Jamb(railway, jamb, new Rise(FootingMetres, Heights.GroundMetres), within));
            }
            var soffit = archway.IsAGirderSpan ? Surface.Iron : Surface.Brickwork;
            shapes.Raised.Add(soffit, Barrel.Turned(railway, profile.Soffit(), archway.Skew, within));
            foreach (var side in Sides.Both) Front(shapes.Raised, railway, archway, profile, side);
        }

        private static Shape Jamb(Railway railway, ArcadeEdge jamb, Rise rise, TrackPoint within)
        {
            var left = -Arcade.HalfWidthMetres;
            var right = Arcade.HalfWidthMetres;
            var corners = new[] { jamb.At(left, rise.FootMetres), jamb.At(right, rise.FootMetres), jamb.At(right, rise.TopMetres), jamb.At(left, rise.TopMetres) };
            return Masonry.Face(railway, corners, within);
        }

        private static void Front(SurfaceShapes surfaces, Railway railway, Archway archway, ArchProfile profile, double side)
        {
            var across = side * Arcade.HalfWidthMetres;
            var skew = archway.Skew;
            var seenFrom = new TrackPoint(archway.Middle, side * SeenFromMetres, profile.CrownMetres);
            var face = archway.IsAGirderSpan ? Surface.Iron : Surface.Brickwork;
            var soffit = profile.Soffit();
            var ring = profile.Ring(RingDepthMetres);
            for (var step = 0; step + 1 < soffit.Count; step++)
            {
                var from = soffit[step];
                var to = soffit[step + 1];
                var proud = across + side * RingStandsProudMetres;
                var voussoirs = new[] { from, to, ring[step + 1], ring[step] };
                var facing = profile.IsFlat ? Reaching(railway, from, to, GirderAboveTheCessMetres) : voussoirs;
                var dress = profile.IsFlat ? Surface.Iron : Surface.Voussoirs;
                surfaces.Add(face, Barrel.Panel(railway, Reaching(railway, from, to, 0), across, skew, seenFrom));
                surfaces.Add(dress, Barrel.Panel(railway, facing, proud, skew, seenFrom));
            }
        }

        private static ArchPoint[] Reaching(Railway railway, ArchPoint from, ArchPoint to, double aboveTheCess)
        {
            var topAtTheStart = new ArchPoint(from.Along, railway.CessMetresAt(from.Along) + aboveTheCess);
            var topAtTheEnd = new ArchPoint(to.Along, railway.CessMetresAt(to.Along) + aboveTheCess);
            return new[] { from, to, topAtTheEnd, topAtTheStart };
        }
    }
}
