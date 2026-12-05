using System;
using ShallowWater.Game.Pound;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Obstructions
{
    public static class ChainAcross
    {
        private const double PostsFromTheCentreMetres = PoundLimits.ChannelHalfWidthMetres + 0.5;
        private const double SagMetres = 0.95;
        private const double AtTheChain = 0;
        private const int EveryOther = 2;
        private const int LyingFlat = 0;
        private const int PadlockedLink = 1;

        public static SurfaceShapes Hung(CutFrame cut)
        {
            var surfaces = new SurfaceShapes();
            var eastRing = ChainPost.Stand(surfaces, cut.At(AtTheChain, -PostsFromTheCentreMetres), cut.Right);
            var westRing = ChainPost.Stand(surfaces, cut.At(AtTheChain, PostsFromTheCentreMetres), cut.Right * -1);
            var links = (int)Math.Ceiling(Offset.Between(eastRing, westRing).Length / ChainLink.PitchMetres);
            var run = ChainSag.Between(eastRing, westRing, SagMetres, links);
            for (var link = 0; link < links; link++)
            {
                var isLyingFlat = link % EveryOther == LyingFlat;
                surfaces.Add(Surface.Iron, ChainLink.Between(run[link], run[link + 1], isLyingFlat));
            }
            Padlock.Hang(surfaces, run[PadlockedLink], cut.Ahead);
            return surfaces;
        }
    }
}
