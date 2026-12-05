using System.Linq;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public sealed class TrackSection
    {
        public const double DeckEdgeMetres = 4.4;
        private const double SixFootHalfWidthMetres = TrackBed.TrackCentreMetres - TrackBed.TrackHalfWidthMetres;
        private const double ShoulderPlaceMetres = TrackBed.BallastOnlyPlaceMetres + TrackBed.BallastFootMetres - TrackBed.BallastTopEdgeMetres;
        private const int SlopesEitherSide = 2;

        public static readonly TrackSection OnItsEarthworks = new TrackSection(TrackBed.CessEdgeMetres, 0);
        public static readonly TrackSection OnADeck = new TrackSection(DeckEdgeMetres, 1);

        private static readonly Surface[] Surfaces = { Surface.Grass, Surface.Lane, Surface.Railway, Surface.Railway, Surface.Railway, Surface.Railway, Surface.Railway, Surface.Lane, Surface.Grass };
        private static readonly double[] PlacesFrom = { 0, 0, ShoulderPlaceMetres, -TrackBed.TrackHalfWidthMetres, TrackBed.BallastOnlyPlaceMetres, -TrackBed.TrackHalfWidthMetres, TrackBed.BallastOnlyPlaceMetres, 0, 0 };
        private static readonly double[] PlacesTo = { 0, 0, TrackBed.BallastOnlyPlaceMetres, TrackBed.TrackHalfWidthMetres, TrackBed.BallastOnlyPlaceMetres, TrackBed.TrackHalfWidthMetres, ShoulderPlaceMetres, 0, 0 };

        private readonly double cessEdgeMetres;
        private readonly int slopesLeftOut;

        private TrackSection(double cessEdgeMetres, int slopesLeftOut)
        {
            this.cessEdgeMetres = cessEdgeMetres;
            this.slopesLeftOut = slopesLeftOut;
        }

        public int BandCount => Surfaces.Length - slopesLeftOut * SlopesEitherSide;
        public bool HasSlopes => slopesLeftOut == 0;

        public Surface SurfaceOf(int band)
        {
            return Surfaces[band + slopesLeftOut];
        }

        public SurfacePlace PlaceFrom(int band, double along)
        {
            return new SurfacePlace(along, PlacesFrom[band + slopesLeftOut]);
        }

        public SurfacePlace PlaceTo(int band, double along)
        {
            return new SurfacePlace(along, PlacesTo[band + slopesLeftOut]);
        }

        public TrackPoint[] EdgesAt(Railway railway, ArcadeEdge station)
        {
            var level = railway.LevelAt(station.Along);
            var cess = TrackBed.CessMetresFor(level);
            var rails = cess + TrackBed.BallastDepthMetres;
            var toe = TrackBed.ToeMetresFor(level);
            var acrosses = new[] { -toe, -cessEdgeMetres, -TrackBed.BallastFootMetres, -TrackBed.BallastTopEdgeMetres, -SixFootHalfWidthMetres, SixFootHalfWidthMetres, TrackBed.BallastTopEdgeMetres, TrackBed.BallastFootMetres, cessEdgeMetres, toe };
            var heights = new[] { Heights.GroundMetres, cess, cess, rails, rails, rails, rails, cess, cess, Heights.GroundMetres };
            var edges = acrosses.Select((across, edge) => station.At(across, heights[edge]));
            return edges.Skip(slopesLeftOut).Take(BandCount + 1).ToArray();
        }
    }
}
