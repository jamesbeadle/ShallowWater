using System;
using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Shapes;

namespace ShallowWater.Game.Rivers
{
    public static class Channels
    {
        private const double UsualRiverWidthMetres = 22;
        private const double UsualBrookWidthMetres = 2.5;
        private const double UsualMillStreamWidthMetres = 7;

        private static readonly Dictionary<string, Channel> ByKind = new Dictionary<string, Channel>
        {
            { LineKinds.River, new Channel(Surface.River, UsualRiverWidthMetres, RiverHeights.RiverBelowTheMeadowMetres) },
            { LineKinds.Brook, new Channel(Surface.Brook, UsualBrookWidthMetres, RiverHeights.BrookBelowTheMeadowMetres) },
            { LineKinds.MillStream, new Channel(Surface.River, UsualMillStreamWidthMetres, RiverHeights.RiverBelowTheMeadowMetres) },
        };

        public static Channel For(string kind)
        {
            var isKnown = ByKind.TryGetValue(kind, out var channel);
            if (isKnown) return channel;
            throw new ArgumentException($"No channel is known for water of kind '{kind}'.", nameof(kind));
        }
    }
}
