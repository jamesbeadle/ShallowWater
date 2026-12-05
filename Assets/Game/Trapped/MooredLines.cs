using System.Collections.Generic;
using ShallowWater.Game.Ground;
using ShallowWater.Game.Mooring;

namespace ShallowWater.Game.Trapped
{
    public readonly struct MooredLines
    {
        public MooredLines(LaidLine bow, LaidLine stern, double slackMetres)
        {
            Bow = bow;
            Stern = stern;
            SlackMetres = slackMetres;
        }

        public LaidLine Bow { get; }
        public LaidLine Stern { get; }
        public double SlackMetres { get; }
        public IEnumerable<GroundPoint> Bollards => new[] { Bow.Anchor, Stern.Anchor };
    }
}
