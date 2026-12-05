using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public static class OverbridgeShapes
    {
        public const double JambMetres = 4.6;
        private const double CrownBelowTheRoadMetres = 0.6;
        private const double SegmentalRiseShare = 1.0 / 3;
        private const double DeckBeyondTheLipMetres = 1;
        private const double TowardsNearer = -1;
        private const double TowardsFarther = 1;

        public static void Raise(RailwayShapes shapes, Railway railway, Overbridge bridge)
        {
            var cess = railway.CessMetresAt(bridge.Along);
            var crown = Heights.GroundMetres - CrownBelowTheRoadMetres;
            var profile = ArchProfile.Turned(Span.Around(0, JambMetres), crown, cess, SegmentalRiseShare);
            var lip = TrackBed.ToeMetresFor(railway.LevelAt(bridge.Along));
            var within = new TrackPoint(bridge.Along, 0, cess);
            var sunk = shapes.Sunk;
            OverbridgeFace.Raise(shapes, railway, new OverbridgeFace(bridge.Near, TowardsNearer, profile, lip, cess));
            OverbridgeFace.Raise(shapes, railway, new OverbridgeFace(bridge.Far, TowardsFarther, profile, lip, cess));
            var soffit = profile.Soffit();
            for (var step = 0; step + 1 < soffit.Count; step++) sunk.Add(Surface.Brickwork, Masonry.Face(railway, Between(bridge, soffit[step], soffit[step + 1]), within));
            foreach (var side in Sides.Both)
            {
                var foot = new ArchPoint(side * JambMetres, cess);
                var spring = new ArchPoint(side * JambMetres, profile.SpringMetres);
                sunk.Add(Surface.Brickwork, Masonry.Face(railway, Between(bridge, foot, spring), within));
            }
            var reach = lip + DeckBeyondTheLipMetres;
            var deck = Between(bridge, new ArchPoint(-reach, Heights.GroundMetres), new ArchPoint(reach, Heights.GroundMetres));
            sunk.Add(Surface.Lane, Masonry.Face(railway, deck, Masonry.Above(within)));
        }

        private static TrackPoint[] Between(Overbridge bridge, ArchPoint from, ArchPoint to)
        {
            var near = bridge.Near;
            var far = bridge.Far;
            return new[] { near.At(from.Along, from.HeightMetres), far.At(from.Along, from.HeightMetres), far.At(to.Along, to.HeightMetres), near.At(to.Along, to.HeightMetres) };
        }
    }
}
