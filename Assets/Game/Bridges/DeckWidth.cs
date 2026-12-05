using ShallowWater.Game.Ground;

namespace ShallowWater.Game.Bridges
{
    public readonly struct DeckWidth
    {
        private const double ShoulderWidthMetres = 0.5;
        private const double ShoulderEasesOverMetres = 6;

        private DeckWidth(double halfWidthMetres, double shoulderMetres)
        {
            HalfWidthMetres = halfWidthMetres;
            ShoulderMetres = shoulderMetres;
        }

        public double HalfWidthMetres { get; }
        public double ShoulderMetres { get; }

        public static DeckWidth At(BridgeSite site, double fromTheCrownMetres, double rampMetres)
        {
            var pastThePiers = fromTheCrownMetres - BridgeForm.PiersStandMetres;
            var isBetweenTheWalls = pastThePiers <= 0;
            if (isBetweenTheWalls) return BetweenTheWalls(site, fromTheCrownMetres);
            var atThePiers = site.DeckHalfWidthMetres + BridgeForm.WingSplayMetres;
            var downTheRamp = Easing.Smooth(pastThePiers / (rampMetres - BridgeForm.PiersStandMetres));
            var halfWidth = Easing.Between(atThePiers, site.FootHalfWidthMetres, downTheRamp);
            var shoulder = Easing.Between(BridgeForm.WallThicknessMetres, ShoulderWidthMetres, Easing.Smooth(pastThePiers / ShoulderEasesOverMetres));
            return new DeckWidth(halfWidth, halfWidth + shoulder);
        }

        private static DeckWidth BetweenTheWalls(BridgeSite site, double fromTheCrownMetres)
        {
            var halfWidth = site.DeckHalfWidthMetres + BridgeForm.SplayAt(fromTheCrownMetres);
            return new DeckWidth(halfWidth, halfWidth + BridgeForm.WallThicknessMetres);
        }
    }
}
