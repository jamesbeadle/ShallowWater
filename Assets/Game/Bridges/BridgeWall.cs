using System;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Bridges
{
    public sealed class BridgeWall
    {
        public const double Downstream = 1;
        public const double Upstream = -1;
        public const double InnerFace = 0;
        public const double OuterFace = BridgeForm.WallThicknessMetres;
        private const double WellOutsideMetres = 200;
        private const double OnTheRoad = 0;
        public static readonly double[] Faces = { Upstream, Downstream };

        private readonly BridgeSite site;
        private readonly BridgeFrame frame;
        private readonly DeckLine deck;

        public BridgeWall(BridgeSite site, BridgeFrame frame, DeckLine deck, double face)
        {
            this.site = site;
            this.frame = frame;
            this.deck = deck;
            Face = face;
        }

        public double Face { get; }
        public Surface Bricks => site.Walls;
        public Surface Ring => site.Ring;

        public double DeckAt(double fromTheCrownMetres)
        {
            return deck.HeightAt(fromTheCrownMetres);
        }

        public double TopAt(double fromTheCrownMetres)
        {
            return DeckAt(fromTheCrownMetres) + BridgeForm.ParapetHeightMetres;
        }

        public WorldPoint At(double fromTheCrownMetres, double beyondTheDeckEdgeMetres, double heightMetres)
        {
            var fromTheRoad = site.DeckHalfWidthMetres + BridgeForm.SplayAt(Math.Abs(fromTheCrownMetres)) + beyondTheDeckEdgeMetres;
            return frame.At(Face * fromTheRoad, BridgeForm.CrownAcrossMetres + fromTheCrownMetres, heightMetres);
        }

        public WorldPoint Outside(double fromTheCrownMetres, double heightMetres)
        {
            return At(fromTheCrownMetres, OuterFace, heightMetres);
        }

        public WorldPoint Outside(ArchPoint point)
        {
            return Outside(point.FromTheCrownMetres, point.HeightMetres);
        }

        public WorldPoint SeenFromTheCanal(double fromTheCrownMetres)
        {
            return frame.At(Face * WellOutsideMetres, BridgeForm.CrownAcrossMetres + fromTheCrownMetres, BridgeForm.CrownMetres);
        }

        public WorldPoint SeenFromTheRoad(double fromTheCrownMetres)
        {
            return frame.At(OnTheRoad, BridgeForm.CrownAcrossMetres + fromTheCrownMetres, BridgeForm.CrownMetres);
        }

        public WorldPoint SeenFromAbove(double fromTheCrownMetres)
        {
            return At(fromTheCrownMetres, InnerFace, WellOutsideMetres);
        }

        public WorldPoint SeenFromBelow(double fromTheCrownMetres)
        {
            return At(fromTheCrownMetres, OuterFace, -WellOutsideMetres);
        }
    }
}
