using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Railways
{
    public readonly struct OverbridgeFace
    {
        private const double SeenFromMetres = 50;
        private const double RingDepthMetres = 0.45;
        private const double RingStandsProudMetres = 0.03;
        private const double ParapetBeyondTheLipMetres = 1.5;
        private const double ParapetHeightMetres = 1.3;
        private const double Half = 0.5;
        private static readonly Scantling Wall = new Scantling(0.4, ParapetHeightMetres);
        private static readonly Scantling Coping = new Scantling(0.52, Parapets.CopingDepthMetres);

        private readonly ArcadeEdge edge;
        private readonly double outwards;
        private readonly ArchProfile profile;
        private readonly double lipMetres;
        private readonly double cessMetres;

        public OverbridgeFace(ArcadeEdge edge, double outwards, ArchProfile profile, double lipMetres, double cessMetres)
        {
            this.edge = edge;
            this.outwards = outwards;
            this.profile = profile;
            this.lipMetres = lipMetres;
            this.cessMetres = cessMetres;
        }

        private TrackPoint SeenFrom => new TrackPoint(edge.Along + outwards * SeenFromMetres, 0, Heights.GroundMetres);
        private ArcadeEdge Proud => new ArcadeEdge(edge.Along + outwards * RingStandsProudMetres, edge.Skew);

        public static void Raise(RailwayShapes shapes, Railway railway, OverbridgeFace face)
        {
            var soffit = face.profile.Soffit();
            var ring = face.profile.Ring(RingDepthMetres);
            for (var step = 0; step + 1 < soffit.Count; step++)
            {
                var spandrel = new[] { soffit[step], soffit[step + 1], new ArchPoint(soffit[step + 1].Along, Heights.GroundMetres), new ArchPoint(soffit[step].Along, Heights.GroundMetres) };
                shapes.Sunk.Add(Surface.Brickwork, face.Panel(railway, face.edge, spandrel));
                shapes.Sunk.Add(Surface.Voussoirs, face.Panel(railway, face.Proud, new[] { soffit[step], soffit[step + 1], ring[step + 1], ring[step] }));
            }
            foreach (var side in Sides.Both) shapes.Sunk.Add(Surface.Brickwork, face.Panel(railway, face.edge, face.Haunch(side)));
            face.RaiseParapet(shapes.Raised, railway);
        }

        private ArchPoint[] Haunch(double side)
        {
            var jamb = side * OverbridgeShapes.JambMetres;
            var lip = side * lipMetres;
            return new[] { new ArchPoint(jamb, cessMetres), new ArchPoint(lip, cessMetres), new ArchPoint(lip, Heights.GroundMetres), new ArchPoint(jamb, Heights.GroundMetres) };
        }

        private Shape Panel(Railway railway, ArcadeEdge plane, ArchPoint[] outline)
        {
            var corners = new TrackPoint[outline.Length];
            for (var corner = 0; corner < outline.Length; corner++) corners[corner] = plane.At(outline[corner].Along, outline[corner].HeightMetres);
            return Masonry.Face(railway, corners, SeenFrom);
        }

        private void RaiseParapet(SurfaceShapes surfaces, Railway railway)
        {
            var reach = lipMetres + ParapetBeyondTheLipMetres;
            var middle = Heights.GroundMetres + ParapetHeightMetres * Half;
            var top = Heights.GroundMetres + ParapetHeightMetres + Parapets.CopingDepthMetres * Half;
            surfaces.Add(Surface.Brickwork, Masonry.Course(railway, edge.At(-reach, middle), edge.At(reach, middle), Wall));
            surfaces.Add(Surface.Dressing, Masonry.Course(railway, edge.At(-reach, top), edge.At(reach, top), Coping));
        }
    }
}
