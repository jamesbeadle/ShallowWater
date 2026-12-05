using System;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class FootbridgeShapes
    {
        private const double DeckAboveTheMeadowMetres = 0.03;
        private const double PlankThicknessMetres = 0.05;
        private const double PlankWidthMetres = 0.22;
        private const double PlankGapMetres = 0.012;
        private const int Planks = 3;
        private const double BearerDepthMetres = 0.2;
        private const double BearerWidthMetres = 0.1;
        private const double BearerFromTheMiddleMetres = 0.24;
        private const double RailFromTheMiddleMetres = 0.4;
        private const double PostMetres = 0.075;
        private const double PostsApartMetres = 1.8;
        private const double PostFromTheEndMetres = 0.15;
        private const double PostBelowTheDeckMetres = 0.25;
        private const double RailTopMetres = 1;
        private const double RailDepthMetres = 0.075;
        private const double RailWidthMetres = 0.05;
        private const double KneeRailTopMetres = 0.55;
        private const double LongestUnproppedMetres = 5;
        private const double TrestleLegMetres = 0.1;
        private const double TrestleBelowTheWaterMetres = 0.3;
        private const double Half = 0.5;
        private static readonly double DeckTop = RiverHeights.MeadowMetres + DeckAboveTheMeadowMetres;
        private static readonly double DeckFoot = DeckTop - PlankThicknessMetres;

        public static void AddTo(SurfaceShapes surfaces, Footbridge bridge)
        {
            var deck = bridge.Deck;
            for (var plank = 0; plank < Planks; plank++)
            {
                var middle = (plank - (Planks - 1) * Half) * (PlankWidthMetres + PlankGapMetres);
                Add(surfaces, bridge, deck, Span.Around(middle, PlankWidthMetres * Half), new Rise(DeckFoot, DeckTop));
            }
            foreach (var side in new[] { -BearerFromTheMiddleMetres, BearerFromTheMiddleMetres })
            {
                Add(surfaces, bridge, deck, Span.Around(side, BearerWidthMetres * Half), new Rise(DeckFoot - BearerDepthMetres, DeckFoot));
            }
            AddHandrail(surfaces, bridge);
            var isPropped = deck.Length > LongestUnproppedMetres;
            if (isPropped) AddTrestle(surfaces, bridge);
        }

        private static void AddHandrail(SurfaceShapes surfaces, Footbridge bridge)
        {
            var deck = bridge.Deck;
            var railed = new Span(deck.From + PostFromTheEndMetres, deck.To - PostFromTheEndMetres);
            var upstream = Span.Around(RailFromTheMiddleMetres, RailWidthMetres * Half);
            var post = Span.Around(RailFromTheMiddleMetres, PostMetres * Half);
            var bays = Math.Max(1, (int)Math.Ceiling(railed.Length / PostsApartMetres));
            for (var bay = 0; bay <= bays; bay++)
            {
                var across = railed.From + railed.Length * bay / bays;
                Add(surfaces, bridge, Span.Around(across, PostMetres * Half), post, new Rise(DeckFoot - PostBelowTheDeckMetres, DeckTop + RailTopMetres));
            }
            foreach (var top in new[] { RailTopMetres, KneeRailTopMetres })
            {
                Add(surfaces, bridge, railed, upstream, new Rise(DeckTop + top - RailDepthMetres, DeckTop + top));
            }
        }

        private static void AddTrestle(SurfaceShapes surfaces, Footbridge bridge)
        {
            var deck = bridge.Deck;
            var legs = new Rise(bridge.WaterMetres - TrestleBelowTheWaterMetres, DeckFoot - BearerDepthMetres);
            var inTheMiddle = Span.Around(deck.Middle, TrestleLegMetres * Half);
            foreach (var side in new[] { -BearerFromTheMiddleMetres, BearerFromTheMiddleMetres })
            {
                Add(surfaces, bridge, inTheMiddle, Span.Around(side, TrestleLegMetres * Half), legs);
            }
        }

        private static void Add(SurfaceShapes surfaces, Footbridge bridge, Span across, Span upstream, Rise rise)
        {
            surfaces.AddBlock(Surface.Timber, bridge.Timber(across, upstream), rise.FootMetres, rise.TopMetres);
        }
    }
}
